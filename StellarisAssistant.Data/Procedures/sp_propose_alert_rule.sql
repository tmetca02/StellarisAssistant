-- Stores a drafted alert rule as 'proposed' (the caller has validated it and run the dry run). A live
-- rule with the same name in the same scope is a unique violation (alert_rules_live_name_key).
CREATE OR REPLACE PROCEDURE sp_propose_alert_rule
(
    p_game_id         bigint,
    p_name            text,
    p_definition      jsonb,
    p_rationale       text   DEFAULT '',
    p_dry_run         jsonb  DEFAULT NULL,
    p_conversation_id bigint DEFAULT NULL,
    p_source          alert_rule_source DEFAULT 'ai',
    INOUT p_alert_rule_id bigint DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO alert_rules (game_id, source, name, definition, rationale, dry_run, conversation_id)
    VALUES (p_game_id, p_source, trim(p_name), p_definition, coalesce(p_rationale, ''), p_dry_run, p_conversation_id)
    RETURNING alert_rule_id INTO p_alert_rule_id;
END;
$$;
