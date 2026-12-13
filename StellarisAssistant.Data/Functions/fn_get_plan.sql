-- One plan at one version (the latest when p_version is null), for the editor and version history.
CREATE OR REPLACE FUNCTION fn_get_plan
(
    p_plan_id bigint,
    p_version integer DEFAULT NULL
)
RETURNS TABLE
(
    plan_id        bigint,
    kind           plan_kind,
    name           text,
    game_version   text,
    source_plan_id bigint,
    source_name    text,
    source_version integer,
    game_id        bigint,
    empire_name    text,
    is_archived    boolean,
    version        integer,
    species_name   text,
    species_archetype text,
    traits         text[],
    secondary_species_name      text,
    secondary_species_archetype text,
    secondary_traits            text[],
    ethics         text[],
    authority      text,
    civics         text[],
    origin         text,
    is_nomadic     boolean,
    strategy       jsonb,
    note           text,
    created_at     timestamptz,
    updated_at     timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT p.plan_id, p.kind, p.name, p.game_version, p.source_plan_id, s.name, p.source_version, p.game_id,
           g.empire_name, p.is_archived, v.version, v.species_name, v.species_archetype, v.traits,
           v.secondary_species_name, v.secondary_species_archetype, v.secondary_traits, v.ethics,
           v.authority, v.civics, v.origin, v.is_nomadic, v.strategy, v.note, p.created_at, p.updated_at
    FROM empire_plans AS p
    JOIN empire_plan_versions AS v ON v.plan_id = p.plan_id
    LEFT JOIN empire_plans AS s ON s.plan_id = p.source_plan_id
    LEFT JOIN games AS g ON g.game_id = p.game_id
    WHERE p.plan_id = p_plan_id
      AND (p_version IS NULL OR v.version = p_version)
    ORDER BY v.version DESC
    LIMIT 1;
$$;
