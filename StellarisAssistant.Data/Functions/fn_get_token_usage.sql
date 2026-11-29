-- Tokens used by chat, per calendar month in the player's time zone, for the last p_months months
-- (this one included), across every game. GROUP BY ROLLUP (month, model) makes the per-model rows
-- and, for each month, a total row in the same pass; GROUPING(model) = 1 marks the totals (their
-- model is null because it was rolled up, not because it's unknown). The grand total ROLLUP also makes
-- is dropped by HAVING. Replies from before models were recorded show as "(not recorded)".
CREATE OR REPLACE FUNCTION fn_get_token_usage
(
    p_months    integer DEFAULT 6,
    p_time_zone text    DEFAULT 'UTC'
)
RETURNS TABLE
(
    month         date,
    model         text,
    input_tokens  bigint,
    output_tokens bigint,
    replies       integer,
    is_total      boolean
)
LANGUAGE sql
STABLE
AS $$
    WITH replies AS
    (
        SELECT date_trunc('month', e.created_at AT TIME ZONE p_time_zone)::date AS month,
               coalesce(e.model, '(not recorded)') AS model,
               coalesce(e.input_tokens, 0) AS input_tokens,
               coalesce(e.output_tokens, 0) AS output_tokens
        FROM chat_entries AS e
        WHERE (e.input_tokens IS NOT NULL OR e.output_tokens IS NOT NULL)
          -- The first day of the earliest month, back in the player's time zone.
          AND e.created_at >= (date_trunc('month', now() AT TIME ZONE p_time_zone)
                               - make_interval(months => greatest(p_months, 1) - 1)) AT TIME ZONE p_time_zone
    )
    SELECT x.month,
           CASE WHEN GROUPING(x.model) = 1 THEN NULL ELSE x.model END,
           sum(x.input_tokens)::bigint,
           sum(x.output_tokens)::bigint,
           count(*)::integer,
           GROUPING(x.model) = 1
    FROM replies AS x
    GROUP BY ROLLUP (x.month, x.model)
    HAVING GROUPING(x.month) = 0
    ORDER BY 1 DESC, 6, sum(x.input_tokens) + sum(x.output_tokens) DESC;
$$;
