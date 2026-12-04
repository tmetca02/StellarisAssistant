-- Stores a batch of advisor-doc section embeddings made by p_model:
-- p_items is [{"guide_section_id": 1, "embedding": [0.1, ...]}] (see sp_save_ref_embeddings).
CREATE OR REPLACE PROCEDURE sp_save_guide_embeddings
(
    p_model text,
    p_items jsonb
)
LANGUAGE sql
AS $$
    UPDATE guide_sections AS s
    SET embedding       = x.embedding::text::vector,
        embedding_model = p_model
    FROM jsonb_to_recordset(p_items) AS x(guide_section_id bigint, embedding jsonb)
    WHERE s.guide_section_id = x.guide_section_id;
$$;
