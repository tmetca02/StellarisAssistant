-- All games, newest activity first. Pass a status to filter.
CREATE OR REPLACE FUNCTION fn_get_games(p_status game_status DEFAULT NULL)
RETURNS TABLE
(
    game_id      bigint,
    save_folder  text,
    empire_name  text,
    game_version text,
    status       game_status,
    created_at   timestamptz,
    updated_at   timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT g.game_id, g.save_folder, g.empire_name, g.game_version, g.status, g.created_at, g.updated_at
    FROM games AS g
    WHERE p_status IS NULL OR g.status = p_status
    ORDER BY g.updated_at DESC;
$$;
