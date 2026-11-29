-- Deletes an alert rule. Its past alerts stay, unlinked (alerts.rule_id ON DELETE SET NULL); a live
-- one resolves at the next save, since nothing reports its fingerprint any more.
CREATE OR REPLACE PROCEDURE sp_delete_alert_rule(p_alert_rule_id bigint)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM alert_rules AS r WHERE r.alert_rule_id = p_alert_rule_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Alert rule % doesn''t exist.', p_alert_rule_id USING ERRCODE = 'no_data_found';
    END IF;
END;
$$;
