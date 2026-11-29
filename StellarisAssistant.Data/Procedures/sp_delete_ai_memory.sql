-- Deletes a memory. p_game_id, when given, limits it to memories that game can see (its own and the
-- all-games ones), so the AI in one game can't delete another game's notes; Settings passes NULL.
CREATE OR REPLACE PROCEDURE sp_delete_ai_memory(p_memory_id bigint, p_game_id bigint DEFAULT NULL)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM ai_memories AS m
    WHERE m.memory_id = p_memory_id
      AND (p_game_id IS NULL OR m.game_id IS NULL OR m.game_id = p_game_id);

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Memory % doesn''t exist (or belongs to another game).', p_memory_id USING ERRCODE = 'no_data_found';
    END IF;
END;
$$;
