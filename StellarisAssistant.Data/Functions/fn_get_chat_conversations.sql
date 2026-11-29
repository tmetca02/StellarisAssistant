-- A game's saved chats, most recently used first, with how many entries each has and the last
-- in-game date it was used on.
CREATE OR REPLACE FUNCTION fn_get_chat_conversations(p_game_id bigint)
RETURNS TABLE
(
    conversation_id   bigint,
    title             text,
    started_game_date stellaris_date,
    last_game_date    stellaris_date,
    entry_count       integer,
    input_tokens      bigint,
    output_tokens     bigint,
    created_at        timestamptz,
    updated_at        timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT c.conversation_id, c.title, c.started_game_date,
           (SELECT max(e.game_date) FROM chat_entries AS e WHERE e.conversation_id = c.conversation_id)::stellaris_date,
           (SELECT count(*) FROM chat_entries AS e WHERE e.conversation_id = c.conversation_id)::integer,
           c.input_tokens, c.output_tokens, c.created_at, c.updated_at
    FROM chat_conversations AS c
    WHERE c.game_id = p_game_id
    ORDER BY c.updated_at DESC, c.conversation_id DESC;
$$;
