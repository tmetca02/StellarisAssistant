-- Phase 6: a plan's founder species gets an archetype (species_class, free text, becomes
-- species_archetype), and plans can hold a second starting species. See Tables/0014.
DO $$
BEGIN
    -- The rename, once: only while the old column is there and the new one isn't.
    IF EXISTS (SELECT 1 FROM information_schema.columns
               WHERE table_name = 'empire_plan_versions' AND column_name = 'species_class')
       AND NOT EXISTS (SELECT 1 FROM information_schema.columns
                       WHERE table_name = 'empire_plan_versions' AND column_name = 'species_archetype') THEN
        ALTER TABLE empire_plan_versions RENAME COLUMN species_class TO species_archetype;
        -- Free text from before ("Mammalian") isn't an archetype: those plans were organic.
        UPDATE empire_plan_versions
        SET species_archetype = 'BIOLOGICAL'
        WHERE species_archetype NOT IN ('BIOLOGICAL', 'LITHOID', 'MACHINE');
        ALTER TABLE empire_plan_versions ALTER COLUMN species_archetype SET DEFAULT 'BIOLOGICAL';
    END IF;
END
$$;

ALTER TABLE empire_plan_versions ADD COLUMN IF NOT EXISTS secondary_species_name text;
ALTER TABLE empire_plan_versions ADD COLUMN IF NOT EXISTS secondary_species_archetype text;
ALTER TABLE empire_plan_versions ADD COLUMN IF NOT EXISTS secondary_traits text[] NOT NULL DEFAULT '{}';

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'empire_plan_versions_archetype') THEN
        ALTER TABLE empire_plan_versions ADD CONSTRAINT empire_plan_versions_archetype CHECK
        (
            species_archetype IN ('BIOLOGICAL', 'LITHOID', 'MACHINE')
            AND (secondary_species_archetype IS NULL OR secondary_species_archetype IN ('BIOLOGICAL', 'LITHOID', 'MACHINE'))
        );
    END IF;
END
$$;

-- The plan functions return the new columns. CREATE OR REPLACE can't change a return type, so drop
-- the old versions, but only while they still return species_class (pg_get_function_result shows
-- the RETURNS TABLE columns); Functions/ then creates the new ones.
DO $$
DECLARE
    v_function regprocedure;
BEGIN
    FOR v_function IN
        SELECT p.oid::regprocedure
        FROM pg_proc AS p
        WHERE p.proname IN ('fn_get_plans', 'fn_get_plan', 'fn_get_game_plan')
          AND pg_get_function_result(p.oid) LIKE '%species_class%'
    LOOP
        EXECUTE format('DROP FUNCTION %s', v_function);
    END LOOP;
END
$$;

-- sp_save_plan's arguments changed, which makes a new procedure (an overload): drop the old signature.
DROP PROCEDURE IF EXISTS sp_save_plan(bigint, plan_kind, text, text, text, text, text[], text[], text, text[], text, jsonb, text, integer);
