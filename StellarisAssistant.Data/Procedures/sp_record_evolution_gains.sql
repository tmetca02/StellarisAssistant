-- Records traits the founder species gained at one save: p_items is
-- [{"trait_key": "trait_robust", "run_count": 3, "by_roll": true}]. A trait already recorded keeps the
-- earlier of the two dates (with that save's run_count and by_roll): the live ingester and the backfill
-- over stored saves can both write, in either order. Idempotent.
CREATE OR REPLACE PROCEDURE sp_record_evolution_gains
(
    p_game_id   bigint,
    p_game_date stellaris_date,
    p_items     jsonb
)
LANGUAGE sql
AS $$
    INSERT INTO evolution_gains AS g (game_id, trait_key, game_date, run_count, by_roll)
    SELECT p_game_id, x.trait_key, p_game_date, x.run_count, x.by_roll
    FROM jsonb_to_recordset(p_items) AS x(trait_key text, run_count integer, by_roll boolean)
    ON CONFLICT (game_id, trait_key) DO UPDATE
        SET game_date = EXCLUDED.game_date,
            run_count = EXCLUDED.run_count,
            by_roll   = EXCLUDED.by_roll
        WHERE EXCLUDED.game_date < g.game_date;
$$;
