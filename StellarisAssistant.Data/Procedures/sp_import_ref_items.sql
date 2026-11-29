-- Replaces one game version's reference data with p_items: a JSON array of items as the Seeder writes
-- them ({"kind","key","name","description","details","definition"}). jsonb_to_recordset unpacks the
-- whole array into rows in one statement; items no longer in the file are deleted. Idempotent.
CREATE OR REPLACE PROCEDURE sp_import_ref_items
(
    p_game_version text,
    p_content_hash text,
    p_items        jsonb,
    INOUT p_item_count integer DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    CREATE TEMP TABLE incoming ON COMMIT DROP AS
    SELECT x.kind::ref_kind AS kind, x.key, x.name, coalesce(x.description, '') AS description,
           coalesce(x.details, '{}'::jsonb) AS details, x.definition
    FROM jsonb_to_recordset(p_items) AS x(kind text, key text, name text, description text, details jsonb, definition jsonb);

    DELETE FROM ref_items AS r
    WHERE r.game_version = p_game_version
      AND NOT EXISTS (SELECT 1 FROM incoming AS i WHERE i.kind = r.kind AND i.key = r.key);

    INSERT INTO ref_items AS r (game_version, kind, key, name, description, details, definition)
    SELECT p_game_version, i.kind, i.key, i.name, i.description, i.details, i.definition
    FROM incoming AS i
    ON CONFLICT (game_version, kind, key) DO UPDATE
        SET name        = EXCLUDED.name,
            description = EXCLUDED.description,
            details     = EXCLUDED.details,
            definition  = EXCLUDED.definition,
            -- New wording, new meaning: embed it again. r.* is the row before the update.
            embedding       = CASE WHEN (r.name, r.description) IS DISTINCT FROM (EXCLUDED.name, EXCLUDED.description)
                                   THEN NULL ELSE r.embedding END,
            embedding_model = CASE WHEN (r.name, r.description) IS DISTINCT FROM (EXCLUDED.name, EXCLUDED.description)
                                   THEN NULL ELSE r.embedding_model END
        -- Leave unchanged rows alone (no dead tuples on a re-import of the same file).
        WHERE (r.name, r.description, r.details, r.definition)
              IS DISTINCT FROM (EXCLUDED.name, EXCLUDED.description, EXCLUDED.details, EXCLUDED.definition);

    SELECT count(*) INTO p_item_count FROM incoming;

    INSERT INTO ref_imports AS m (game_version, content_hash, item_count)
    VALUES (p_game_version, p_content_hash, p_item_count)
    ON CONFLICT (game_version) DO UPDATE
        SET content_hash = EXCLUDED.content_hash,
            item_count   = EXCLUDED.item_count,
            imported_at  = now();

    DROP TABLE incoming;
END;
$$;
