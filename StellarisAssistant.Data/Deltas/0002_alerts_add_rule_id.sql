-- alerts.rule_id links an alert to the alert rule that raised it (NULL for the built-in detectors).
-- The foreign key is added here rather than in Tables/0007_alerts.sql, because alert_rules is
-- created after alerts (Tables/0012_alert_rules.sql). Deleting a rule keeps its past alerts.
ALTER TABLE alerts ADD COLUMN IF NOT EXISTS rule_id bigint;

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'alerts_rule_id_fkey') THEN
        ALTER TABLE alerts
            ADD CONSTRAINT alerts_rule_id_fkey FOREIGN KEY (rule_id) REFERENCES alert_rules (alert_rule_id) ON DELETE SET NULL;
    END IF;
END
$$;
