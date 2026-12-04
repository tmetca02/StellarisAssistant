-- The traits a game's founder species gained, in the order it gained them.
CREATE OR REPLACE FUNCTION fn_get_evolution_gains
(
    p_game_id bigint
)
RETURNS TABLE
(
    trait_key text,
    game_date stellaris_date,
    run_count integer,
    by_roll   boolean
)
LANGUAGE sql
STABLE
AS $$
    SELECT g.trait_key, g.game_date, g.run_count, g.by_roll
    FROM evolution_gains AS g
    WHERE g.game_id = p_game_id
    ORDER BY g.game_date, g.trait_key;
$$;
