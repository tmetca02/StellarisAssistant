-- JSON Merge Patch (RFC 7386): applies p_patch to p_target.
--   * a patch that isn't an object replaces the target
--   * object members merge recursively; a member set to null is removed
-- Arrays are replaced whole, which is why the state is keyed by id (planets, fleets...) rather than
-- stored as arrays. StellarisAssistant.Services.State.JsonMergePatch is the C# twin that builds
-- the patches; both must agree, which the history tests check.
--
-- plpgsql rather than sql: a sql function's body is checked when it's created, and this one calls itself.
CREATE OR REPLACE FUNCTION fn_jsonb_merge_patch(p_target jsonb, p_patch jsonb)
RETURNS jsonb
LANGUAGE plpgsql
IMMUTABLE
PARALLEL SAFE
AS $$
BEGIN
    IF p_patch IS NULL OR jsonb_typeof(p_patch) <> 'object' THEN
        RETURN p_patch;
    END IF;

    IF p_target IS NULL OR jsonb_typeof(p_target) <> 'object' THEN
        p_target := '{}'::jsonb;
    END IF;

    RETURN
    (
        SELECT COALESCE(jsonb_object_agg(m.key, m.value), '{}'::jsonb)
        FROM
        (
            -- Members the patch doesn't mention stay as they are.
            SELECT t.key, t.value
            FROM jsonb_each(p_target) AS t
            WHERE NOT p_patch ? t.key

            UNION ALL

            -- Members it sets (not null) are merged in; null ones drop out here.
            SELECT p.key, fn_jsonb_merge_patch(p_target -> p.key, p.value)
            FROM jsonb_each(p_patch) AS p
            WHERE jsonb_typeof(p.value) <> 'null'
        ) AS m
    );
END;
$$;

-- Folds a sequence of patches, in the ORDER BY given: the first value (a bookmark) merged onto
-- nothing is itself, and each delta after it is applied in turn.
--   SELECT agg_jsonb_merge_patch(payload ORDER BY game_date) FROM snapshots WHERE ...
-- In this file so it's always created after the function it calls.
CREATE OR REPLACE AGGREGATE agg_jsonb_merge_patch(jsonb)
(
    SFUNC = fn_jsonb_merge_patch,
    STYPE = jsonb
);
