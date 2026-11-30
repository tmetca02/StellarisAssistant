-- Deletes a plan and its versions (ON DELETE CASCADE). Runs started from it keep their copy; their
-- source_plan_id becomes null (ON DELETE SET NULL).
CREATE OR REPLACE PROCEDURE sp_delete_plan
(
    p_plan_id bigint
)
LANGUAGE sql
AS $$
    DELETE FROM empire_plans AS p WHERE p.plan_id = p_plan_id;
$$;
