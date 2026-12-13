-- Starts a run of a template for a game: a new run plan whose version 1 copies the template's latest
-- version (INSERT ... SELECT), linked to the game. A run the game was following is archived first, so
-- the game follows the new one (see empire_plans_one_run_per_game).
CREATE OR REPLACE PROCEDURE sp_start_plan_run
(
    p_template_id   bigint,
    p_game_id       bigint,
    INOUT p_plan_id bigint DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_template empire_plans;
    v_version  integer;
BEGIN
    SELECT p.* INTO v_template FROM empire_plans AS p WHERE p.plan_id = p_template_id AND p.kind = 'template';
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Template % doesn''t exist.', p_template_id USING ERRCODE = 'no_data_found';
    END IF;

    SELECT max(v.version) INTO v_version FROM empire_plan_versions AS v WHERE v.plan_id = p_template_id;

    UPDATE empire_plans AS p
    SET is_archived = true, updated_at = now()
    WHERE p.game_id = p_game_id AND p.kind = 'run' AND NOT p.is_archived;

    INSERT INTO empire_plans (kind, name, game_version, source_plan_id, source_version, game_id)
    VALUES ('run', v_template.name, v_template.game_version, p_template_id, v_version, p_game_id)
    RETURNING plan_id INTO p_plan_id;

    INSERT INTO empire_plan_versions
        (plan_id, version, species_name, species_archetype, traits, secondary_species_name, secondary_species_archetype,
         secondary_traits, ethics, authority, civics, origin, is_nomadic, strategy, note)
    SELECT p_plan_id, 1, v.species_name, v.species_archetype, v.traits, v.secondary_species_name, v.secondary_species_archetype,
           v.secondary_traits, v.ethics, v.authority, v.civics, v.origin, v.is_nomadic, v.strategy,
           format('Started from version %s of the template.', v.version)
    FROM empire_plan_versions AS v
    WHERE v.plan_id = p_template_id AND v.version = v_version;
END;
$$;
