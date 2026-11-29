-- What a chat shows, in order: questions, replies (with the tools they used), notices and errors.
-- tsv is a stored generated column, so past chats are searchable (fn_search_chat_entries) without
-- keeping a second copy of the text in step.
CREATE TABLE IF NOT EXISTS chat_entries
(
    entry_id        bigint          GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    conversation_id bigint          NOT NULL REFERENCES chat_conversations (conversation_id) ON DELETE CASCADE,
    seq             integer         NOT NULL,
    kind            chat_entry_kind NOT NULL,
    text            text            NOT NULL,
    tool_calls      jsonb           NOT NULL DEFAULT '[]'::jsonb,
    input_tokens    bigint,
    output_tokens   bigint,
    game_date       stellaris_date,
    created_at      timestamptz     NOT NULL DEFAULT now(),
    tsv             tsvector        GENERATED ALWAYS AS (to_tsvector('english', text)) STORED,

    CONSTRAINT chat_entries_conversation_seq_key UNIQUE (conversation_id, seq)
);

CREATE INDEX IF NOT EXISTS chat_entries_tsv_idx ON chat_entries USING gin (tsv);
