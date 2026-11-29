-- One reference item with its full definition. No row if the key isn't known for that version.
CREATE OR REPLACE FUNCTION fn_get_ref_item(p_game_version text, p_kind ref_kind, p_key text)
RETURNS TABLE
(
    ref_item_id bigint,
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
    SELECT r.ref_item_id, r.kind, r.key, r.name, r.description, r.details, r.definition
    FROM ref_items AS r
    WHERE r.game_version = p_game_version
      AND r.kind = p_kind
      AND r.key = p_key;
$$;
