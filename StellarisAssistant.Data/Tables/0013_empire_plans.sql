-- Empire plans: what the Empire Library lists. The content lives in empire_plan_versions, one row per
-- saved version, so a plan's history is kept and a run records which template version it came from.
--
-- A run belongs to one game (game_id) and a game follows one run at a time: the partial unique index
-- allows any number of archived runs per game, but only one that isn't. The CHECK keeps game_id on
-- runs only. Deleting a game unlinks its runs (SET NULL) rather than losing the plans.
CREATE TABLE IF NOT EXISTS empire_plans
(
    plan_id        bigint      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kind           plan_kind   NOT NULL,
    name           text        NOT NULL,
    game_version   text        NOT NULL,
    -- For a run: the template and version it was started from (kept if the template is deleted).
    source_plan_id bigint      REFERENCES empire_plans (plan_id) ON DELETE SET NULL,
    source_version integer,
    game_id        bigint      REFERENCES games (game_id) ON DELETE SET NULL,
    is_archived    boolean     NOT NULL DEFAULT false,
    created_at     timestamptz NOT NULL DEFAULT now(),
    updated_at     timestamptz NOT NULL DEFAULT now(),

    CONSTRAINT empire_plans_name_not_blank CHECK (btrim(name) <> ''),
    CONSTRAINT empire_plans_game_only_on_runs CHECK (kind = 'run' OR game_id IS NULL)
);

CREATE UNIQUE INDEX IF NOT EXISTS empire_plans_one_run_per_game
    ON empire_plans (game_id) WHERE kind = 'run' AND NOT is_archived AND game_id IS NOT NULL;
