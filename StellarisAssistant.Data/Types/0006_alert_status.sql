-- Where an alert is in its lifecycle. C#: StellarisAssistant.Core.AlertStatus.
--   open:         raised and not yet seen to
--   acknowledged: seen; stays listed until the condition clears, reopens if it gets more severe
--   snoozed:      hidden until snoozed_until (an in-game date), then open again if still true
--   resolved:     the condition cleared; a recurrence raises a new alert
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'alert_status') THEN
        CREATE TYPE alert_status AS ENUM ('open', 'acknowledged', 'snoozed', 'resolved');
    END IF;
END
$$;
