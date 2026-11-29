-- What the AI chose to remember while working with the player, kept across chats and games.
-- game_id NULL = about the player, for every game (playstyle, preferences); otherwise about that game
-- (a plan, a decision). C#: StellarisAssistant.Core.AiMemory. The player can read and delete them all
-- in Settings.
CREATE TABLE IF NOT EXISTS ai_memories
(
    memory_id         bigint         GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    game_id           bigint         REFERENCES games (game_id) ON DELETE CASCADE,
    content           text           NOT NULL CHECK (length(content) BETWEEN 1 AND 2000),
    created_game_date stellaris_date,
    conversation_id   bigint         REFERENCES chat_conversations (conversation_id) ON DELETE SET NULL,
    created_at        timestamptz    NOT NULL DEFAULT now(),
    updated_at        timestamptz    NOT NULL DEFAULT now(),
    tsv               tsvector       GENERATED ALWAYS AS (to_tsvector('english', content)) STORED
);

CREATE INDEX IF NOT EXISTS ai_memories_game_idx ON ai_memories (game_id);
CREATE INDEX IF NOT EXISTS ai_memories_tsv_idx ON ai_memories USING gin (tsv);
