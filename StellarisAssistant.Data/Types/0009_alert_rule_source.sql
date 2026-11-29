-- Who wrote an alert rule. C#: StellarisAssistant.Core.AlertRuleSource.
--   builtin: shipped with the app
--   ai:      drafted by the AI in chat and approved by the player
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'alert_rule_source') THEN
        CREATE TYPE alert_rule_source AS ENUM ('builtin', 'ai');
    END IF;
END
$$;
