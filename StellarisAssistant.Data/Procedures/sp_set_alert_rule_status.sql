-- The player's decisions on a rule:
--   proposed -> active (approve) or dismissed
--   active   -> off
--   off      -> active or dismissed
-- Anything else (reviving a dismissed rule, re-proposing) is refused: propose a new rule instead.
CREATE OR REPLACE PROCEDURE sp_set_alert_rule_status(p_alert_rule_id bigint, p_status alert_rule_status)
LANGUAGE plpgsql
AS $$
DECLARE
    v_status alert_rule_status;
BEGIN
    SELECT r.status INTO v_status FROM alert_rules AS r WHERE r.alert_rule_id = p_alert_rule_id FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Alert rule % doesn''t exist.', p_alert_rule_id USING ERRCODE = 'no_data_found';
    END IF;

    IF NOT ((v_status = 'proposed' AND p_status IN ('active', 'dismissed'))
         OR (v_status = 'active' AND p_status = 'off')
         OR (v_status = 'off' AND p_status IN ('active', 'dismissed'))) THEN
        RAISE EXCEPTION 'An alert rule can''t go from % to %.', v_status, p_status USING ERRCODE = 'check_violation';
    END IF;

    UPDATE alert_rules AS r
    SET status      = p_status,
        updated_at  = now(),
        approved_at = CASE WHEN p_status = 'active' THEN coalesce(r.approved_at, now()) ELSE r.approved_at END
    WHERE r.alert_rule_id = p_alert_rule_id;
END;
$$;
