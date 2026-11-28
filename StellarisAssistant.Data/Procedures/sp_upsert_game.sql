-- Registers a save folder as a game, or refreshes its name and version. Returns the game_id.
-- Call from Npgsql: CALL sp_upsert_game(@save_folder, @empire_name, @game_version, NULL);
CREATE OR REPLACE PROCEDURE sp_upsert_game
(
    p_save_folder  text,
    p_empire_name  text,
    p_game_version text,
    INOUT p_game_id bigint DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO games AS g (save_folder, empire_name, game_version)
    VALUES (p_save_folder, p_empire_name, p_game_version)
    ON CONFLICT (save_folder) DO UPDATE
        SET empire_name  = EXCLUDED.empire_name,
            game_version = EXCLUDED.game_version,
            updated_at   = now()
    RETURNING g.game_id INTO p_game_id;
END;
$$;
