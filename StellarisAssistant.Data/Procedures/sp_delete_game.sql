-- Deletes a game and everything recorded for it. Saves, metrics, current state, alerts, alert rules,
-- chats and AI memories about the game go with it (ON DELETE CASCADE). Plan runs would only lose their
-- game_id (ON DELETE SET NULL) and linger with nothing to follow, so they're deleted first; the
-- library plans they were started from stay. Player-wide memories and rules (game_id NULL) stay too.
-- A later save in the same folder records the game again from scratch.
CREATE OR REPLACE PROCEDURE sp_delete_game
(
    p_game_id bigint
)
LANGUAGE sql
AS $$
    DELETE FROM empire_plans AS p WHERE p.kind = 'run' AND p.game_id = p_game_id;
    DELETE FROM games AS g WHERE g.game_id = p_game_id;
$$;
