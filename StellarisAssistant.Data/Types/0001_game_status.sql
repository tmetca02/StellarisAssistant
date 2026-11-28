-- Lifecycle of a game (one save folder). C#: StellarisAssistant.Core.GameStatus.
-- CREATE TYPE has no IF NOT EXISTS, so guard it. New values go in a delta:
--   ALTER TYPE game_status ADD VALUE IF NOT EXISTS '<value>' AFTER '<value>';
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'game_status') THEN
        CREATE TYPE game_status AS ENUM ('active', 'archived');
    END IF;
END
$$;
