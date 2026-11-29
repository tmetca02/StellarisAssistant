-- Applies one save's detector and rule results to a game's alerts. p_alerts is a JSON array of
-- candidates ({"detector","fingerprint","severity","title","detail","evidence","rule_id"}, rule_id
-- only for alerts raised by an alert rule); it is the full set for the
-- save, so anything unresolved that it no longer mentions has cleared:
--   1. snoozes that end on or before p_game_date wake up (back to open)
--   2. MERGE: a candidate with a live alert updates it (an acknowledged alert that got more severe
--      reopens); a new fingerprint inserts an open alert
--   3. live alerts missing from p_alerts resolve at p_game_date
-- Saves arrive in date order (sp_save_snapshot refuses older ones); a date before the game's latest
-- alert update is ignored, so a replayed save can't reopen history. p_raised returns how many alerts
-- were new.
CREATE OR REPLACE PROCEDURE sp_apply_alerts
(
    p_game_id   bigint,
    p_game_date stellaris_date,
    p_alerts    jsonb,
    INOUT p_raised integer DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    p_raised := 0;

    IF EXISTS (SELECT 1 FROM alerts AS a WHERE a.game_id = p_game_id AND a.updated_at > p_game_date) THEN
        RETURN;
    END IF;

    -- One row per fingerprint (the most severe), so MERGE never matches a target row twice.
    CREATE TEMP TABLE incoming ON COMMIT DROP AS
    SELECT DISTINCT ON (x.fingerprint)
           x.detector, x.fingerprint, x.severity::alert_severity AS severity, x.title,
           coalesce(x.detail, '') AS detail, coalesce(x.evidence, '{}'::jsonb) AS evidence, x.rule_id
    FROM jsonb_to_recordset(coalesce(p_alerts, '[]'::jsonb))
         AS x(detector text, fingerprint text, severity text, title text, detail text, evidence jsonb, rule_id bigint)
    ORDER BY x.fingerprint, x.severity::alert_severity DESC;

    UPDATE alerts AS a
    SET status = 'open', snoozed_until = NULL
    WHERE a.game_id = p_game_id
      AND a.status = 'snoozed'
      AND a.snoozed_until <= p_game_date;

    SELECT count(*) INTO p_raised
    FROM incoming AS i
    WHERE NOT EXISTS (SELECT 1 FROM alerts AS a
                      WHERE a.game_id = p_game_id AND a.fingerprint = i.fingerprint AND a.status <> 'resolved');

    MERGE INTO alerts AS a
    USING incoming AS i
       ON a.game_id = p_game_id
      AND a.fingerprint = i.fingerprint
      AND a.status <> 'resolved'
    WHEN MATCHED THEN
        UPDATE SET severity      = i.severity,
                   peak_severity = greatest(a.peak_severity, i.severity),
                   title         = i.title,
                   detail        = i.detail,
                   evidence      = i.evidence,
                   rule_id       = i.rule_id,
                   updated_at    = p_game_date,
                   status        = CASE WHEN a.status = 'acknowledged' AND i.severity > a.severity
                                        THEN 'open'::alert_status ELSE a.status END
    WHEN NOT MATCHED THEN
        INSERT (game_id, detector, fingerprint, severity, peak_severity, title, detail, evidence, rule_id,
                status, raised_at, updated_at)
        VALUES (p_game_id, i.detector, i.fingerprint, i.severity, i.severity, i.title, i.detail, i.evidence, i.rule_id,
                'open', p_game_date, p_game_date);

    -- On PostgreSQL 17+ this could be a third MERGE branch (WHEN NOT MATCHED BY SOURCE), but the
    -- target would then have to be narrowed to this game's live rows first; a plain UPDATE says it directly.
    UPDATE alerts AS a
    SET status = 'resolved', resolved_at = p_game_date, snoozed_until = NULL, updated_at = p_game_date
    WHERE a.game_id = p_game_id
      AND a.status <> 'resolved'
      AND NOT EXISTS (SELECT 1 FROM incoming AS i WHERE i.fingerprint = a.fingerprint);

    DROP TABLE incoming;
END;
$$;
