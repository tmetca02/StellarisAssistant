-- Links a run to a game (p_game_id), or unlinks it (null). The game's previous run, if any, is
-- archived so the game follows this one. Linking also un-archives the run.
CREATE OR REPLACE PROCEDURE sp_link_plan_run
(
    p_plan_id bigint,
    p_game_id bigint DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM empire_plans AS p WHERE p.plan_id = p_plan_id AND p.kind = 'run') THEN
        RAISE EXCEPTION 'Run % doesn''t exist.', p_plan_id USING ERRCODE = 'no_data_found';
    END IF;

    IF p_game_id IS NOT NULL THEN
        UPDATE empire_plans AS p
        SET is_archived = true, updated_at = now()
        WHERE p.game_id = p_game_id AND p.kind = 'run' AND NOT p.is_archived AND p.plan_id <> p_plan_id;
    END IF;

    UPDATE empire_plans AS p
    SET game_id     = p_game_id,
        is_archived = CASE WHEN p_game_id IS NULL THEN p.is_archived ELSE false END,
        updated_at  = now()
    WHERE p.plan_id = p_plan_id;
END;
$$;
