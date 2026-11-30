-- How far p_model has got through one game version's reference data. count(*) FILTER (WHERE ...)
-- counts a subset in the same pass as the total.
CREATE OR REPLACE FUNCTION fn_get_ref_embedding_status
(
    p_game_version text,
    p_model        text
)
RETURNS TABLE
(
    item_count     integer,
    embedded_count integer
)
LANGUAGE sql
STABLE
AS $$
    SELECT count(*)::integer,
           (count(*) FILTER (WHERE r.embedding IS NOT NULL AND r.embedding_model = p_model))::integer
    FROM ref_items AS r
    WHERE r.game_version = p_game_version
      AND r.kind <> 'scripted_trigger';
$$;
