-- Where an alert rule is. C#: StellarisAssistant.Core.AlertRuleStatus.
--   proposed:  drafted (by the AI) and waiting for the player; never evaluated
--   active:    approved; evaluated after every save
--   off:       approved once, switched off for now; its alerts resolve at the next save
--   dismissed: turned down or retired; kept so the AI doesn't propose it again
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'alert_rule_status') THEN
        CREATE TYPE alert_rule_status AS ENUM ('proposed', 'active', 'off', 'dismissed');
    END IF;
END
$$;
