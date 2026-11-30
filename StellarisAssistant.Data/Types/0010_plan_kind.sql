-- An empire plan is a template (a design and strategy to reuse) or a run (one game's copy, linked to
-- that game, which can drift from its template as the game goes). C#: StellarisAssistant.Core.PlanKind.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'plan_kind') THEN
        CREATE TYPE plan_kind AS ENUM ('template', 'run');
    END IF;
END
$$;
