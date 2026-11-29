-- The model's side of a chat: every message it was sent or produced, in order, as Microsoft.Extensions.AI
-- serializes a ChatMessage (role plus typed contents: text, function calls, function results). The
-- system prompt isn't stored; it's rebuilt for the current save when a chat is reopened.
CREATE TABLE IF NOT EXISTS chat_messages
(
    message_id      bigint      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    conversation_id bigint      NOT NULL REFERENCES chat_conversations (conversation_id) ON DELETE CASCADE,
    seq             integer     NOT NULL,
    role            text        NOT NULL,
    message         jsonb       NOT NULL,
    created_at      timestamptz NOT NULL DEFAULT now(),

    CONSTRAINT chat_messages_conversation_seq_key UNIQUE (conversation_id, seq)
);
