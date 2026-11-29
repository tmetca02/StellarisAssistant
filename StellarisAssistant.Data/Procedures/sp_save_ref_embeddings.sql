-- Stores a batch of embeddings made by p_model: p_items is [{"ref_item_id": 1, "embedding": [0.1, ...]}].
-- A JSON array of numbers prints as "[0.1, -0.2]", which is pgvector's own text format, so
-- (embedding)::text::vector converts it with no client-side vector type.
CREATE OR REPLACE PROCEDURE sp_save_ref_embeddings
(
    p_model text,
    p_items jsonb
)
LANGUAGE sql
AS $$
    UPDATE ref_items AS r
    SET embedding       = x.embedding::text::vector,
        embedding_model = p_model
    FROM jsonb_to_recordset(p_items) AS x(ref_item_id bigint, embedding jsonb)
    WHERE r.ref_item_id = x.ref_item_id;
$$;
