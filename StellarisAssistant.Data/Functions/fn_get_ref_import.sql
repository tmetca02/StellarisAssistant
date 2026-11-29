-- The reference file a game version was last imported from. No row if it never was.
CREATE OR REPLACE FUNCTION fn_get_ref_import(p_game_version text)
RETURNS TABLE
(
    content_hash text,
    item_count   integer,
    imported_at  timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT m.content_hash, m.item_count, m.imported_at
    FROM ref_imports AS m
    WHERE m.game_version = p_game_version;
$$;
