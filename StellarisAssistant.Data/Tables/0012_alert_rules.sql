-- Structured alert rules, evaluated after each save beside the built-in detectors.
-- C#: StellarisAssistant.Core.AlertRule; the definition is StellarisAssistant.Core.AlertRuleDefinition
-- as JSON ({"subject","metric","comparison","threshold","clear_at","sustained","severity","title"}).
-- game_id NULL: the rule applies to every game. AI rules start as 'proposed' and run only once the
-- player approves them. dry_run keeps what the rule would have done over the stored history when it
-- was proposed, so the player can judge its noise before approving.
CREATE TABLE IF NOT EXISTS alert_rules
(
    alert_rule_id   bigint            GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    game_id         bigint            REFERENCES games (game_id) ON DELETE CASCADE,
    source          alert_rule_source NOT NULL,
    name            text              NOT NULL CHECK (length(trim(name)) > 0),
    definition      jsonb             NOT NULL,
    status          alert_rule_status NOT NULL DEFAULT 'proposed',
    rationale       text              NOT NULL DEFAULT '',
    dry_run         jsonb,
    conversation_id bigint            REFERENCES chat_conversations (conversation_id) ON DELETE SET NULL,
    created_at      timestamptz       NOT NULL DEFAULT now(),
    updated_at      timestamptz       NOT NULL DEFAULT now(),
    approved_at     timestamptz,

    CONSTRAINT alert_rules_definition_check CHECK (jsonb_typeof(definition) = 'object')
);

-- No two live rules with the same name in the same scope (case-insensitive). An expression index:
-- coalesce puts every all-games rule in one scope, lower() ignores case; dismissed rules don't count.
CREATE UNIQUE INDEX IF NOT EXISTS alert_rules_live_name_key
    ON alert_rules (coalesce(game_id, 0), lower(trim(name)))
    WHERE status <> 'dismissed';

CREATE INDEX IF NOT EXISTS alert_rules_game_idx ON alert_rules (game_id, status);
