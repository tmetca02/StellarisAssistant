-- Hybrid search over the advisor docs for the AI's search_guides tool: full-text (any of the query's
-- words) and meaning (cosine distance to the query's embedding, same model only), fused by reciprocal
-- rank as in fn_search_ref_items_hybrid. Full-text puts the sections holding every word first: in long
-- sections the any-word rank alone favours a common word repeated often ("trait") over the topic. p_kind limits it to one kind of doc. Without an embedding it's
-- a full-text search; with neither words nor embedding it finds nothing.
CREATE OR REPLACE FUNCTION fn_search_guide_sections_hybrid
(
    p_query     text,
    p_embedding text           DEFAULT NULL,
    p_model     text           DEFAULT NULL,
    p_kind      guide_doc_kind DEFAULT NULL,
    p_limit     integer        DEFAULT 6
)
RETURNS TABLE
(
    guide_section_id     bigint,
    file_name            text,
    title                text,
    kind                 guide_doc_kind,
    page                 text,
    heading              text,
    wiki_version         text,
    potentially_outdated boolean,
    body                 text,
    rank                 real,
    matched_by           text
)
LANGUAGE sql
STABLE
AS $$
    WITH candidates AS
    (
        SELECT s.guide_section_id, s.tsv, s.embedding, s.embedding_model
        FROM guide_sections AS s
        JOIN guide_docs AS d ON d.guide_doc_id = s.guide_doc_id
        WHERE p_kind IS NULL OR d.kind = p_kind
    ),
    words AS
    (
        SELECT nullif(replace(plainto_tsquery('english', coalesce(p_query, ''))::text, '&', '|'), '')::tsquery AS q,
               plainto_tsquery('english', coalesce(p_query, '')) AS every
    ),
    by_text AS
    (
        SELECT c.guide_section_id,
               row_number() OVER (ORDER BY c.tsv @@ w.every DESC, ts_rank_cd(c.tsv, w.q) DESC, c.guide_section_id) AS position
        FROM candidates AS c, words AS w
        WHERE w.q IS NOT NULL AND c.tsv @@ w.q
        ORDER BY 2
        LIMIT 50
    ),
    by_meaning AS
    (
        SELECT c.guide_section_id, row_number() OVER (ORDER BY c.embedding <=> p_embedding::vector) AS position
        FROM candidates AS c
        WHERE p_embedding IS NOT NULL AND c.embedding_model = p_model
        ORDER BY 2
        LIMIT 50
    ),
    fused AS
    (
        SELECT coalesce(t.guide_section_id, m.guide_section_id) AS guide_section_id,
               coalesce(1.0 / (60 + t.position), 0) + coalesce(1.0 / (60 + m.position), 0) AS score,
               CASE WHEN t.guide_section_id IS NOT NULL AND m.guide_section_id IS NOT NULL THEN 'both'
                    WHEN t.guide_section_id IS NOT NULL THEN 'text'
                    ELSE 'meaning' END AS matched_by
        FROM by_text AS t
        FULL JOIN by_meaning AS m ON m.guide_section_id = t.guide_section_id
    )
    SELECT s.guide_section_id, d.file_name, d.title, d.kind, s.page, s.heading, s.wiki_version,
           s.potentially_outdated, s.body, f.score::real, f.matched_by
    FROM fused AS f
    JOIN guide_sections AS s ON s.guide_section_id = f.guide_section_id
    JOIN guide_docs AS d ON d.guide_doc_id = s.guide_doc_id
    ORDER BY f.score DESC, s.guide_section_id
    LIMIT p_limit;
$$;
