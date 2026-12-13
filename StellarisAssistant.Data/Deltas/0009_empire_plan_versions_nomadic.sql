-- Plans record whether the empire is nomadic (the designer's Nomads toggle). See Tables/0014.
ALTER TABLE empire_plan_versions ADD COLUMN IF NOT EXISTS is_nomadic boolean NOT NULL DEFAULT false;

-- The plan functions return the new column. CREATE OR REPLACE can't change a return type, so drop the
-- old versions while they don't return it yet; Functions/ then creates the new ones.
DO $$
DECLARE
    v_function regprocedure;
BEGIN
    FOR v_function IN
        SELECT p.oid::regprocedure
        FROM pg_proc AS p
        WHERE p.proname IN ('fn_get_plans', 'fn_get_plan', 'fn_get_game_plan')
          AND pg_get_function_result(p.oid) NOT LIKE '%is_nomadic%'
    LOOP
        EXECUTE format('DROP FUNCTION %s', v_function);
    END LOOP;
END
$$;

-- sp_save_plan gained p_is_nomadic, which makes a new procedure (an overload): drop the old signature.
DROP PROCEDURE IF EXISTS sp_save_plan(bigint, plan_kind, text, text, text, text, text[], text, text, text[], text[], text, text[], text, jsonb, text, integer);
