-- One row per detected save folder (one playthrough).
-- plan_id is added with the empire_plans table in Phase 6.
CREATE TABLE IF NOT EXISTS games
(
    game_id      bigint      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    save_folder  text        NOT NULL,
    empire_name  text        NOT NULL,
    game_version text        NOT NULL,
    status       game_status NOT NULL DEFAULT 'active',
    created_at   timestamptz NOT NULL DEFAULT now(),
    updated_at   timestamptz NOT NULL DEFAULT now(),

    CONSTRAINT games_save_folder_key UNIQUE (save_folder)
);
