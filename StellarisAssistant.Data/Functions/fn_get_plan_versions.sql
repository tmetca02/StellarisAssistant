-- A plan's version history, newest first.
CREATE OR REPLACE FUNCTION fn_get_plan_versions
(
    p_plan_id bigint
)
RETURNS TABLE
(
    version    integer,
    note       text,
    created_at timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT v.version, v.note, v.created_at
    FROM empire_plan_versions AS v
    WHERE v.plan_id = p_plan_id
    ORDER BY v.version DESC;
$$;
