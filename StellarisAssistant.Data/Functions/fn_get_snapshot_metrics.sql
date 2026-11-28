-- A game's metrics rows in date order, optionally between two dates (inclusive).
CREATE OR REPLACE FUNCTION fn_get_snapshot_metrics
(
    p_game_id   bigint,
    p_from_date stellaris_date DEFAULT NULL,
    p_to_date   stellaris_date DEFAULT NULL
)
RETURNS SETOF snapshot_metrics
LANGUAGE sql
STABLE
AS $$
    SELECT m.*
    FROM snapshot_metrics AS m
    WHERE m.game_id = p_game_id
      AND (p_from_date IS NULL OR m.game_date >= p_from_date)
      AND (p_to_date IS NULL OR m.game_date <= p_to_date)
    ORDER BY m.game_date;
$$;
