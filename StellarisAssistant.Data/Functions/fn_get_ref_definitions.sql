-- Reference items of the given kinds with their full definitions: what the design rules engine
-- evaluates (civic and origin potential/possible, trait limits, ethic categories). p_kinds is an
-- array of the enum, matched with = ANY, so one call fetches every kind the engine needs.
CREATE OR REPLACE FUNCTION fn_get_ref_definitions
(
    p_game_version text,
    p_kinds        ref_kind[]
)
RETURNS TABLE
(
    kind        ref_kind,
    key         text,
    name        text,
    description text,
    details     jsonb,
    definition  jsonb
)
LANGUAGE sql
STABLE
AS $$
    SELECT r.kind, r.key, r.name, r.description, r.details, r.definition
    FROM ref_items AS r
    WHERE r.game_version = p_game_version
      AND r.kind = ANY (p_kinds)
    ORDER BY r.kind, r.key;
$$;
