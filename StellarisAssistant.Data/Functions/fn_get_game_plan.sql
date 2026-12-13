-- The run a game follows (its latest version), or no row: what the sector board's Plan tab shows.
CREATE OR REPLACE FUNCTION fn_get_game_plan
(
    p_game_id bigint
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
    JOIN LATERAL
    (
        SELECT x.* FROM empire_plan_versions AS x
        WHERE x.plan_id = p.plan_id
        ORDER BY x.version DESC
        LIMIT 1
    ) AS v ON true
    LEFT JOIN empire_plans AS s ON s.plan_id = p.source_plan_id
    LEFT JOIN games AS g ON g.game_id = p.game_id
    WHERE p.game_id = p_game_id AND p.kind = 'run' AND NOT p.is_archived;
$$;
