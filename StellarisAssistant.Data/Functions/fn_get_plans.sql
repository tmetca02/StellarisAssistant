-- The Empire Library's list: every plan with its latest version, templates first, then by last change.
-- LEFT JOIN LATERAL picks each plan's newest version (a plan always has one, but LEFT keeps a plan
-- visible even if it somehow had none). Archived plans only with p_include_archived.
CREATE OR REPLACE FUNCTION fn_get_plans
(
    p_include_archived boolean DEFAULT false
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
    LEFT JOIN empire_plans AS s ON s.plan_id = p.source_plan_id
    LEFT JOIN games AS g ON g.game_id = p.game_id
    LEFT JOIN LATERAL
    (
        SELECT x.* FROM empire_plan_versions AS x
        WHERE x.plan_id = p.plan_id
        ORDER BY x.version DESC
        LIMIT 1
    ) AS v ON true
    WHERE p_include_archived OR NOT p.is_archived
    ORDER BY p.kind, p.updated_at DESC;
$$;
