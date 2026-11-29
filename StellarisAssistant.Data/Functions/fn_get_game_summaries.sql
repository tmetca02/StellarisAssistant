-- Every recorded game for the game picker, most recently played first, with its stored history at a
-- glance: the first and latest in-game dates and how many saves were ingested (snapshot_metrics keeps
-- a row per save). LEFT JOIN LATERAL runs the per-game aggregate once for each game row, and a game
-- with no saves yet still appears (its dates NULL, its count 0).
CREATE OR REPLACE FUNCTION fn_get_game_summaries()
RETURNS TABLE
(
    game_id          bigint,
    save_folder      text,
    empire_name      text,
    game_version     text,
    status           game_status,
    first_game_date  stellaris_date,
    latest_game_date stellaris_date,
    save_count       integer,
    updated_at       timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT g.game_id, g.save_folder, g.empire_name, g.game_version, g.status,
           h.first_date::stellaris_date, h.latest_date::stellaris_date, coalesce(h.saves, 0)::integer, g.updated_at
    FROM games AS g
    LEFT JOIN LATERAL
    (
        SELECT min(m.game_date) AS first_date, max(m.game_date) AS latest_date, count(*) AS saves
        FROM snapshot_metrics AS m
        WHERE m.game_id = g.game_id
    ) AS h ON true
    ORDER BY g.updated_at DESC, g.game_id DESC;
$$;
