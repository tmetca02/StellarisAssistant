-- The next advisor-doc sections p_model hasn't embedded, with the text to embed: the doc's title, the
-- page and headings, then the body, so a section of a table still says what it's about.
CREATE OR REPLACE FUNCTION fn_get_guide_sections_to_embed
(
    p_model text,
    p_limit integer DEFAULT 32
)
RETURNS TABLE
(
    guide_section_id bigint,
    text             text
)
LANGUAGE sql
STABLE
AS $$
    SELECT s.guide_section_id,
           concat_ws(' › ', d.title, nullif(s.page, ''), nullif(s.heading, '')) || E'\n' || s.body
    FROM guide_sections AS s
    JOIN guide_docs AS d ON d.guide_doc_id = s.guide_doc_id
    WHERE s.embedding IS NULL OR s.embedding_model IS DISTINCT FROM p_model
    ORDER BY s.guide_section_id
    LIMIT p_limit;
$$;
