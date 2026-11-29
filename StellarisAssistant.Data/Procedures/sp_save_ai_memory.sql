-- Records a memory, or rewrites one when p_memory_id is given (its scope and origin stay). Returns
-- the memory's id. Rewriting an id that doesn't exist (or was deleted) is an error, so the AI learns
-- its list is out of date instead of silently creating a duplicate.
CREATE OR REPLACE PROCEDURE sp_save_ai_memory
(
    p_game_id         bigint,
    p_content         text,
    p_game_date       stellaris_date DEFAULT NULL,
    p_conversation_id bigint         DEFAULT NULL,
    INOUT p_memory_id bigint         DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    IF p_memory_id IS NULL THEN
        INSERT INTO ai_memories (game_id, content, created_game_date, conversation_id)
        VALUES (p_game_id, trim(p_content), p_game_date, p_conversation_id)
        RETURNING memory_id INTO p_memory_id;
        RETURN;
    END IF;

    UPDATE ai_memories AS m
    SET content = trim(p_content), updated_at = now()
    WHERE m.memory_id = p_memory_id
      AND (m.game_id IS NULL OR m.game_id = p_game_id);

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Memory % doesn''t exist (or belongs to another game).', p_memory_id USING ERRCODE = 'no_data_found';
    END IF;
END;
$$;
