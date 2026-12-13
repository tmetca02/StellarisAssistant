-- Saves a plan: a new plan (p_plan_id null) gets version 1; an existing one gets the next version,
-- unless the content is the same as its latest version (then nothing is added). Either way p_plan_id
-- and p_version come back as the CALL's result row. The plan row is locked first, so two saves can't
-- take the same version number.
CREATE OR REPLACE PROCEDURE sp_save_plan
(
    INOUT p_plan_id     bigint,
    p_kind              plan_kind,
    p_name              text,
    p_game_version      text,
    p_species_name      text    DEFAULT '',
    p_species_archetype text    DEFAULT 'BIOLOGICAL',
    p_traits            text[]  DEFAULT '{}',
    p_secondary_species_name      text   DEFAULT NULL,
    p_secondary_species_archetype text   DEFAULT NULL,
    p_secondary_traits            text[] DEFAULT '{}',
    p_ethics            text[]  DEFAULT '{}',
    p_authority         text    DEFAULT NULL,
    p_civics            text[]  DEFAULT '{}',
    p_origin            text    DEFAULT NULL,
    p_is_nomadic        boolean DEFAULT false,
    p_strategy          jsonb   DEFAULT '{"traditions": [], "ascension_perks": [], "notes": ""}',
    p_note              text    DEFAULT '',
    INOUT p_version     integer DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_latest empire_plan_versions;
BEGIN
    IF p_plan_id IS NULL THEN
        INSERT INTO empire_plans (kind, name, game_version)
        VALUES (p_kind, btrim(p_name), p_game_version)
        RETURNING plan_id INTO p_plan_id;
    ELSE
        UPDATE empire_plans AS p
        SET name = btrim(p_name), updated_at = now()
        WHERE p.plan_id = p_plan_id;
        IF NOT FOUND THEN
            RAISE EXCEPTION 'Plan % doesn''t exist.', p_plan_id USING ERRCODE = 'no_data_found';
        END IF;

        SELECT v.* INTO v_latest
        FROM empire_plan_versions AS v
        WHERE v.plan_id = p_plan_id
        ORDER BY v.version DESC
        LIMIT 1;

        -- A row comparison: every column equal (IS NOT DISTINCT FROM treats two nulls as equal).
        IF FOUND AND (v_latest.species_name, v_latest.species_archetype, v_latest.traits,
                      v_latest.secondary_species_name, v_latest.secondary_species_archetype, v_latest.secondary_traits,
                      v_latest.ethics, v_latest.authority, v_latest.civics, v_latest.origin, v_latest.is_nomadic, v_latest.strategy)
              IS NOT DISTINCT FROM
                     (coalesce(p_species_name, ''), coalesce(p_species_archetype, 'BIOLOGICAL'), coalesce(p_traits, '{}'),
                      p_secondary_species_name, p_secondary_species_archetype, coalesce(p_secondary_traits, '{}'),
                      coalesce(p_ethics, '{}'), p_authority, coalesce(p_civics, '{}'), p_origin, coalesce(p_is_nomadic, false), p_strategy) THEN
            p_version := v_latest.version;
            RETURN;
        END IF;
    END IF;

    INSERT INTO empire_plan_versions AS v
        (plan_id, version, species_name, species_archetype, traits, secondary_species_name, secondary_species_archetype,
         secondary_traits, ethics, authority, civics, origin, is_nomadic, strategy, note)
    VALUES
        (p_plan_id,
         coalesce((SELECT max(x.version) FROM empire_plan_versions AS x WHERE x.plan_id = p_plan_id), 0) + 1,
         coalesce(p_species_name, ''), coalesce(p_species_archetype, 'BIOLOGICAL'), coalesce(p_traits, '{}'),
         p_secondary_species_name, p_secondary_species_archetype, coalesce(p_secondary_traits, '{}'), coalesce(p_ethics, '{}'),
         p_authority, coalesce(p_civics, '{}'), p_origin, coalesce(p_is_nomadic, false), p_strategy, coalesce(p_note, ''))
    RETURNING v.version INTO p_version;
END;
$$;
