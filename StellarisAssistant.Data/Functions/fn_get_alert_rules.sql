-- The alert rules a game sees (its own and the all-games ones): proposed first (waiting for the
-- player), then active, then off; dismissed ones only when asked. With p_status, only that status.
CREATE OR REPLACE FUNCTION fn_get_alert_rules
(
    p_game_id           bigint,
    p_status            alert_rule_status DEFAULT NULL,
    p_include_dismissed boolean           DEFAULT false
)
RETURNS TABLE
(
    alert_rule_id bigint,
    game_id       bigint,
    source        alert_rule_source,
    name          text,
    definition    jsonb,
    status        alert_rule_status,
    rationale     text,
    dry_run       jsonb,
    created_at    timestamptz,
    approved_at   timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT r.alert_rule_id, r.game_id, r.source, r.name, r.definition, r.status, r.rationale, r.dry_run,
           r.created_at, r.approved_at
    FROM alert_rules AS r
    WHERE (r.game_id IS NULL OR r.game_id = p_game_id)
      AND (p_status IS NULL OR r.status = p_status)
      AND (p_include_dismissed OR p_status = 'dismissed' OR r.status <> 'dismissed')
    ORDER BY r.status, r.created_at DESC;
$$;
