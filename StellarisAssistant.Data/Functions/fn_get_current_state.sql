-- The cached latest state of a game. No row before its first snapshot.
CREATE OR REPLACE FUNCTION fn_get_current_state(p_game_id bigint)
RETURNS TABLE
(
    snapshot_id        bigint,
    game_date          stellaris_date,
    last_bookmark_date stellaris_date,
    state              jsonb
)
LANGUAGE sql
STABLE
AS $$
    SELECT c.snapshot_id, c.game_date, c.last_bookmark_date, c.state
    FROM current_state AS c
    WHERE c.game_id = p_game_id;
$$;
