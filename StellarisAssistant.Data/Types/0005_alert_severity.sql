-- How urgent an alert is. C#: StellarisAssistant.Core.AlertSeverity. The order matters: enums compare
-- by declaration order, so severity > 'warning', greatest(...) and ORDER BY severity DESC all work.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'alert_severity') THEN
        CREATE TYPE alert_severity AS ENUM ('info', 'warning', 'critical');
    END IF;
END
$$;
