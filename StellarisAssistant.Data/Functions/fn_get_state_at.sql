-- A game's state as of p_game_date: the nearest bookmark at or before it, with every delta after
-- that bookmark up to the date applied in order. Returns no row before the first snapshot.
-- game_date is the save the state reflects, which is earlier than asked once deltas have been
-- rolled up (older history is kept at bookmark resolution).
--
-- plpgsql so the aggregate (created later, in fn_jsonb_merge_patch.sql) isn't needed at create time.
CREATE OR REPLACE FUNCTION fn_get_state_at(p_game_id bigint, p_game_date stellaris_date)
RETURNS TABLE
(
    snapshot_id bigint,
    game_date   stellaris_date,
    state       jsonb
)
LANGUAGE plpgsql
STABLE
AS $$
BEGIN
    RETURN QUERY
    WITH bookmark AS
    (
        SELECT b.game_date
        FROM snapshots AS b
        WHERE b.game_id = p_game_id
          AND b.kind = 'bookmark'
          AND b.game_date <= p_game_date
        ORDER BY b.game_date DESC
        LIMIT 1
    )
    SELECT (array_agg(s.snapshot_id ORDER BY s.game_date DESC))[1],
           max(s.game_date)::stellaris_date, -- aggregates return the domain's base type (text)
           agg_jsonb_merge_patch(s.payload ORDER BY s.game_date)
    FROM snapshots AS s
    JOIN bookmark AS bm ON s.game_date >= bm.game_date
    WHERE s.game_id = p_game_id
      AND s.game_date <= p_game_date
    HAVING count(*) > 0;
END;
$$;
