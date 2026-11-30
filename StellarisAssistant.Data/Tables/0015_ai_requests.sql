-- AI requests made outside a chat (the empire wizard's suggestions): what each cost, so the monthly
-- token budget and the usage table count them along with chat replies (fn_get_token_usage).
-- source says what asked ("wizard:traits"); nothing of the request or answer is kept.
CREATE TABLE IF NOT EXISTS ai_requests
(
    request_id    bigint      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    source        text        NOT NULL,
    model         text,
    input_tokens  bigint      NOT NULL DEFAULT 0,
    output_tokens bigint      NOT NULL DEFAULT 0,
    created_at    timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ai_requests_created_at_idx ON ai_requests (created_at);
