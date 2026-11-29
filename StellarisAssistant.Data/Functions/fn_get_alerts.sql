-- A game's alerts: unresolved ones (open, acknowledged, snoozed) first, most severe and newest first;
-- resolved ones after them when p_include_resolved, most recently resolved first, up to p_limit rows.
CREATE OR REPLACE FUNCTION fn_get_alerts
(
    p_game_id          bigint,
    p_include_resolved boolean DEFAULT false,
    p_limit            integer DEFAULT 200
)
RETURNS TABLE
(
    alert_id      bigint,
    detector      text,
    fingerprint   text,
    severity      alert_severity,
    title         text,
    detail        text,
    evidence      jsonb,
    status        alert_status,
    raised_at     stellaris_date,
    updated_at    stellaris_date,
    resolved_at   stellaris_date,
    snoozed_until stellaris_date
)
LANGUAGE sql
STABLE
AS $$
    SELECT a.alert_id, a.detector, a.fingerprint, a.severity, a.title, a.detail, a.evidence,
           a.status, a.raised_at, a.updated_at, a.resolved_at, a.snoozed_until
    FROM alerts AS a
    WHERE a.game_id = p_game_id
      AND (p_include_resolved OR a.status <> 'resolved')
    ORDER BY a.status = 'resolved',
             CASE WHEN a.status = 'resolved' THEN NULL ELSE a.severity END DESC NULLS LAST,
             coalesce(a.resolved_at, a.raised_at) DESC,
             a.alert_id DESC
    LIMIT p_limit;
$$;
