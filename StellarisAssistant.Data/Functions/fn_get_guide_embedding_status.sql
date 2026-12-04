-- How far p_model has got through the advisor docs' sections.
CREATE OR REPLACE FUNCTION fn_get_guide_embedding_status
(
    p_model text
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
           (count(*) FILTER (WHERE s.embedding IS NOT NULL AND s.embedding_model = p_model))::integer
    FROM guide_sections AS s;
$$;
