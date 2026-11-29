-- Alerts raised by the detectors and by approved alert rules (rule_id; its foreign key is added by
-- Deltas/0002_alerts_add_rule_id.sql, since alert_rules is created after this table). C#: StellarisAssistant.Core.Alert.
-- The fingerprint names what an alert is about ('runway:minerals', 'stability:<colony>'): while it's
-- unresolved, each later save updates the same row; when a save no longer reports it, it resolves.
-- Dates are in-game: raised_at and updated_at are the saves that first and last reported it.
CREATE TABLE IF NOT EXISTS alerts
(
    alert_id        bigint         GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    game_id         bigint         NOT NULL REFERENCES games (game_id) ON DELETE CASCADE,
    detector        text           NOT NULL,
    fingerprint     text           NOT NULL,
    severity        alert_severity NOT NULL,
    peak_severity   alert_severity NOT NULL,
    title           text           NOT NULL,
    detail          text           NOT NULL DEFAULT '',
    evidence        jsonb          NOT NULL DEFAULT '{}'::jsonb,
    status          alert_status   NOT NULL DEFAULT 'open',
    raised_at       stellaris_date NOT NULL,
    updated_at      stellaris_date NOT NULL,
    resolved_at     stellaris_date,
    snoozed_until   stellaris_date,
    acknowledged_at timestamptz,
    rule_id         bigint,

    CONSTRAINT alerts_resolved_check CHECK ((status = 'resolved') = (resolved_at IS NOT NULL)),
    CONSTRAINT alerts_snoozed_check  CHECK ((status = 'snoozed') = (snoozed_until IS NOT NULL))
);

-- At most one unresolved alert per fingerprint per game. A partial unique index: resolved rows are
-- outside it, so the history can hold any number of past alerts with the same fingerprint.
CREATE UNIQUE INDEX IF NOT EXISTS alerts_live_fingerprint_key
    ON alerts (game_id, fingerprint)
    WHERE status <> 'resolved';

-- The panel's history, newest first.
CREATE INDEX IF NOT EXISTS alerts_game_raised_idx ON alerts (game_id, raised_at DESC);
