-- One saved chat about a game. C#: StellarisAssistant.Core.ChatConversation.
-- Two logs hang off it: chat_entries (what the panel shows and search reads) and chat_messages (the
-- exact history the model saw, tool calls and results included, so a reopened chat keeps its context).
CREATE TABLE IF NOT EXISTS chat_conversations
(
    conversation_id   bigint         GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    game_id           bigint         NOT NULL REFERENCES games (game_id) ON DELETE CASCADE,
    title             text           NOT NULL,
    started_game_date stellaris_date,
    input_tokens      bigint         NOT NULL DEFAULT 0,
    output_tokens     bigint         NOT NULL DEFAULT 0,
    created_at        timestamptz    NOT NULL DEFAULT now(),
    updated_at        timestamptz    NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS chat_conversations_game_updated_idx ON chat_conversations (game_id, updated_at DESC);
