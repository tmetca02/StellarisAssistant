-- The imported advisor docs for the Settings page, with how many of each doc's sections p_model has
-- embedded (0 when p_model is null). A correlated count per doc is cheap at a few dozen docs.
CREATE OR REPLACE FUNCTION fn_get_guide_docs
(
    p_model text DEFAULT NULL
)
RETURNS TABLE
(
    guide_doc_id   bigint,
    file_name      text,
    title          text,
    kind           guide_doc_kind,
    content_hash   text,
    section_count  integer,
    embedded_count integer,
    imported_at    timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT d.guide_doc_id, d.file_name, d.title, d.kind, d.content_hash, d.section_count,
           (SELECT count(*)::integer FROM guide_sections AS s
            WHERE s.guide_doc_id = d.guide_doc_id AND s.embedding IS NOT NULL AND s.embedding_model = p_model),
           d.imported_at
    FROM guide_docs AS d
    ORDER BY d.file_name;
$$;
