-- Starts a saved chat for a game. The title is the first question, shortened by the caller.
CREATE OR REPLACE PROCEDURE sp_create_chat_conversation
(
    p_game_id               bigint,
    p_title                 text,
    p_game_date             stellaris_date DEFAULT NULL,
    INOUT p_conversation_id bigint DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO chat_conversations (game_id, title, started_game_date)
    VALUES (p_game_id, p_title, p_game_date)
    RETURNING conversation_id INTO p_conversation_id;
END;
$$;
