-- Stores one advisor doc and its sections: p_sections is a JSON array of
-- {"page","heading","wiki_version","potentially_outdated","body"} in reading order. The doc row is
-- upserted by file name; its sections are matched by position. A section whose text changed loses its
-- embedding (it's embedded again); one that didn't keeps it; positions past the new end are deleted.
-- WITH ORDINALITY numbers the array's elements, which become the positions. Idempotent.
CREATE OR REPLACE PROCEDURE sp_import_guide_doc
(
    p_file_name    text,
    p_title        text,
    p_kind         guide_doc_kind,
    p_content_hash text,
    p_sections     jsonb,
    INOUT p_section_count integer DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_doc_id bigint;
BEGIN
    INSERT INTO guide_docs AS d (file_name, title, kind, content_hash)
    VALUES (p_file_name, p_title, p_kind, p_content_hash)
    ON CONFLICT (file_name) DO UPDATE
        SET title        = EXCLUDED.title,
            kind         = EXCLUDED.kind,
            content_hash = EXCLUDED.content_hash,
            imported_at  = now()
    RETURNING d.guide_doc_id INTO v_doc_id;

    CREATE TEMP TABLE incoming ON COMMIT DROP AS
    SELECT x.position::integer AS position,
           coalesce(x.section ->> 'page', '') AS page,
           coalesce(x.section ->> 'heading', '') AS heading,
           nullif(x.section ->> 'wiki_version', '') AS wiki_version,
           coalesce((x.section ->> 'potentially_outdated')::boolean, false) AS potentially_outdated,
           x.section ->> 'body' AS body
    FROM jsonb_array_elements(p_sections) WITH ORDINALITY AS x(section, position);

    DELETE FROM guide_sections AS s
    WHERE s.guide_doc_id = v_doc_id
      AND s.position > (SELECT coalesce(max(i.position), 0) FROM incoming AS i);

    INSERT INTO guide_sections AS s (guide_doc_id, position, page, heading, wiki_version, potentially_outdated, body)
    SELECT v_doc_id, i.position, i.page, i.heading, i.wiki_version, i.potentially_outdated, i.body
    FROM incoming AS i
    ON CONFLICT (guide_doc_id, position) DO UPDATE
        SET page                 = EXCLUDED.page,
            heading              = EXCLUDED.heading,
            wiki_version         = EXCLUDED.wiki_version,
            potentially_outdated = EXCLUDED.potentially_outdated,
            body                 = EXCLUDED.body,
            embedding            = CASE WHEN (s.page, s.heading, s.body) IS DISTINCT FROM (EXCLUDED.page, EXCLUDED.heading, EXCLUDED.body)
                                        THEN NULL ELSE s.embedding END,
            embedding_model      = CASE WHEN (s.page, s.heading, s.body) IS DISTINCT FROM (EXCLUDED.page, EXCLUDED.heading, EXCLUDED.body)
                                        THEN NULL ELSE s.embedding_model END
        WHERE (s.page, s.heading, s.wiki_version, s.potentially_outdated, s.body)
              IS DISTINCT FROM (EXCLUDED.page, EXCLUDED.heading, EXCLUDED.wiki_version, EXCLUDED.potentially_outdated, EXCLUDED.body);

    SELECT count(*) INTO p_section_count FROM incoming;
    UPDATE guide_docs SET section_count = p_section_count WHERE guide_doc_id = v_doc_id;

    DROP TABLE incoming;
END;
$$;
