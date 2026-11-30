-- Archives a plan (hidden from the library's main list, and an archived run is no longer what its game
-- follows) or brings it back. Un-archiving a run whose game now follows another run unlinks it from
-- the game rather than breaking the one-run-per-game rule.
CREATE OR REPLACE PROCEDURE sp_set_plan_archived
(
    p_plan_id     bigint,
    p_is_archived boolean
)
LANGUAGE sql
AS $$
    UPDATE empire_plans AS p
    SET is_archived = p_is_archived,
        game_id     = CASE
                          WHEN NOT p_is_archived AND p.game_id IS NOT NULL AND EXISTS
                               (SELECT 1 FROM empire_plans AS o
                                WHERE o.game_id = p.game_id AND o.kind = 'run' AND NOT o.is_archived AND o.plan_id <> p.plan_id)
                          THEN NULL
                          ELSE p.game_id
                      END,
        updated_at  = now()
    WHERE p.plan_id = p_plan_id;
$$;
