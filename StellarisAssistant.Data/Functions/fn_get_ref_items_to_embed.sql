-- The next items of one game version that p_model hasn't embedded yet (none yet, or made by another
-- model), with the text to embed: the kind, the name and the description, so "Rapid Breeders" carries
-- "species trait" and what it does.
CREATE OR REPLACE FUNCTION fn_get_ref_items_to_embed
(
    p_game_version text,
    p_model        text,
    p_limit        integer DEFAULT 64
)
RETURNS TABLE
(
    ref_item_id bigint,
    text        text
)
LANGUAGE sql
STABLE
AS $$
    SELECT r.ref_item_id,
           replace(r.kind::text, '_', ' ') || ': ' || r.name
           || CASE WHEN r.description <> '' THEN '. ' || r.description ELSE '' END
    FROM ref_items AS r
    WHERE r.game_version = p_game_version
      AND r.kind <> 'scripted_trigger' -- rules-engine plumbing, never searched by meaning
      AND (r.embedding IS NULL OR r.embedding_model IS DISTINCT FROM p_model)
    ORDER BY r.ref_item_id
    LIMIT p_limit;
$$;
