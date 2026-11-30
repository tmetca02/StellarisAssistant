-- Hybrid search for the AI's search_reference tool: full-text and meaning, fused.
--
--   by_text:    full-text matches on ANY of the query's words (plainto_tsquery joins them with &, so the
--               & are swapped for |): a question like "which trait helps food" finds items that mention
--               food even though no item contains every word. Ranked by ts_rank_cd.
--   by_meaning: the items nearest the query's embedding by cosine distance (<=>, pgvector), comparing
--               only vectors made by the same model (p_model). Skipped when p_embedding is null.
--
-- Reciprocal rank fusion merges the two lists by position, not score (a ts_rank and a distance aren't
-- on the same scale): each list adds 1 / (60 + position), so an item high in both lists wins, and an
-- item only one method finds still places. FULL JOIN keeps items found by either.
-- p_embedding is text ("[0.1, ...]") so the client needs no vector type; it's cast once here.
CREATE OR REPLACE FUNCTION fn_search_ref_items_hybrid
(
    p_game_version       text,
    p_query              text,
    p_embedding          text     DEFAULT NULL,
    p_model              text     DEFAULT NULL,
    p_kind               ref_kind DEFAULT NULL,
    p_limit              integer  DEFAULT 10,
    p_include_unplayable boolean  DEFAULT false
)
RETURNS TABLE
(
    ref_item_id bigint,
    kind        ref_kind,
    key         text,
    name        text,
    description text,
    details     jsonb,
    rank        real,
    matched_by  text
)
LANGUAGE sql
STABLE
AS $$
    WITH candidates AS
    (
        SELECT r.*
        FROM ref_items AS r
        WHERE r.game_version = p_game_version
          AND (r.kind = p_kind OR (p_kind IS NULL AND r.kind <> 'scripted_trigger'))
          AND (p_include_unplayable OR coalesce(r.details ->> 'playable', 'yes') <> 'no')
    ),
    words AS
    (
        SELECT nullif(replace(plainto_tsquery('english', coalesce(p_query, ''))::text, '&', '|'), '')::tsquery AS q
    ),
    by_text AS
    (
        SELECT c.ref_item_id, row_number() OVER (ORDER BY ts_rank_cd(c.tsv, w.q) DESC, c.name) AS position
        FROM candidates AS c, words AS w
        WHERE w.q IS NOT NULL AND c.tsv @@ w.q
        ORDER BY 2
        LIMIT 50
    ),
    by_meaning AS
    (
        SELECT c.ref_item_id, row_number() OVER (ORDER BY c.embedding <=> p_embedding::vector) AS position
        FROM candidates AS c
        WHERE p_embedding IS NOT NULL AND c.embedding_model = p_model
        ORDER BY 2
        LIMIT 50
    ),
    fused AS
    (
        SELECT coalesce(t.ref_item_id, m.ref_item_id) AS ref_item_id,
               coalesce(1.0 / (60 + t.position), 0) + coalesce(1.0 / (60 + m.position), 0) AS score,
               CASE WHEN t.ref_item_id IS NOT NULL AND m.ref_item_id IS NOT NULL THEN 'both'
                    WHEN t.ref_item_id IS NOT NULL THEN 'text'
                    ELSE 'meaning' END AS matched_by
        FROM by_text AS t
        FULL JOIN by_meaning AS m ON m.ref_item_id = t.ref_item_id
    )
    SELECT r.ref_item_id, r.kind, r.key, r.name, r.description, r.details, f.score::real, f.matched_by
    FROM fused AS f
    JOIN ref_items AS r ON r.ref_item_id = f.ref_item_id
    ORDER BY f.score DESC, r.name
    LIMIT p_limit;
$$;
