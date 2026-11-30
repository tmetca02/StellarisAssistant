-- Records one AI request made outside a chat, for the token budget and usage.
CREATE OR REPLACE PROCEDURE sp_record_ai_request
(
    p_source        text,
    p_model         text   DEFAULT NULL,
    p_input_tokens  bigint DEFAULT 0,
    p_output_tokens bigint DEFAULT 0
)
LANGUAGE sql
AS $$
    INSERT INTO ai_requests (source, model, input_tokens, output_tokens)
    VALUES (p_source, nullif(btrim(p_model), ''), coalesce(p_input_tokens, 0), coalesce(p_output_tokens, 0));
$$;
