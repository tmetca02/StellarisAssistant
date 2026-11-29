-- The player's actions on an alert: acknowledge it, snooze it until an in-game date, or reopen it.
-- Resolving is left to sp_apply_alerts (an alert resolves when the save stops reporting it), and a
-- resolved alert can't be changed. p_snoozed_until is required for 'snoozed' and ignored otherwise.
CREATE OR REPLACE PROCEDURE sp_set_alert_status
(
    p_alert_id      bigint,
    p_status        alert_status,
    p_snoozed_until stellaris_date DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_status alert_status;
BEGIN
    SELECT a.status INTO v_status FROM alerts AS a WHERE a.alert_id = p_alert_id FOR UPDATE;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Alert % doesn''t exist.', p_alert_id USING ERRCODE = 'no_data_found';
    ELSIF v_status = 'resolved' THEN
        RAISE EXCEPTION 'Alert % is resolved and can''t be changed.', p_alert_id USING ERRCODE = 'check_violation';
    ELSIF p_status = 'resolved' THEN
        RAISE EXCEPTION 'Alerts resolve when the condition clears; acknowledge or snooze instead.' USING ERRCODE = 'invalid_parameter_value';
    ELSIF p_status = 'snoozed' AND p_snoozed_until IS NULL THEN
        RAISE EXCEPTION 'Snoozing needs p_snoozed_until.' USING ERRCODE = 'null_value_not_allowed';
    END IF;

    UPDATE alerts AS a
    SET status          = p_status,
        snoozed_until   = CASE WHEN p_status = 'snoozed' THEN p_snoozed_until END,
        acknowledged_at = CASE WHEN p_status = 'acknowledged' THEN now() ELSE a.acknowledged_at END
    WHERE a.alert_id = p_alert_id;
END;
$$;
