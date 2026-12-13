-- Every saved version of a plan, newest = highest version. Versions are never updated, only added
-- (sp_save_plan), so "what did the plan say in 2240" is a lookup.
--
-- The design is typed columns, arrays for the lists (text[]), so the rules engine and queries can use
-- them directly: "plans with this civic" is civics @> ARRAY['civic_x'], which the GIN index answers.
-- The strategy is jsonb, because it's an ordered, nested list the app reads whole:
--   {"traditions":      [{"tree": "tradition_expansion", "picks": ["tr_expansion_...", ...], "note": ""}],
--    "ascension_perks": [{"perk": "ap_technological_ascendancy", "note": ""}],
--    "notes": ""}
-- The CHECK only guards the shape the board relies on (both lists are arrays).
--
-- The founder species has an archetype (what decides its trait points and which traits it can take):
-- BIOLOGICAL (organic), LITHOID or MACHINE. Some origins and civics add a second starting species
-- (Syncretic Evolution, Necrophage, Machine Servitors...): its columns are null/empty without one.
-- is_nomadic is the designer's Nomads choice (the Nomads DLC): a nomadic empire lives on arkships.
CREATE TABLE IF NOT EXISTS empire_plan_versions
(
    plan_id       bigint      NOT NULL REFERENCES empire_plans (plan_id) ON DELETE CASCADE,
    version       integer     NOT NULL,
    species_name  text        NOT NULL DEFAULT '',
    species_archetype text    NOT NULL DEFAULT 'BIOLOGICAL',
    traits        text[]      NOT NULL DEFAULT '{}',
    secondary_species_name      text,
    secondary_species_archetype text,
    secondary_traits            text[] NOT NULL DEFAULT '{}',
    ethics        text[]      NOT NULL DEFAULT '{}',
    authority     text,
    civics        text[]      NOT NULL DEFAULT '{}',
    origin        text,
    -- A nomadic empire (the empire designer's Nomads toggle): it decides which origins and civics fit.
    is_nomadic    boolean     NOT NULL DEFAULT false,
    strategy      jsonb       NOT NULL DEFAULT '{"traditions": [], "ascension_perks": [], "notes": ""}',
    -- What changed in this version, in the player's words (optional).
    note          text        NOT NULL DEFAULT '',
    created_at    timestamptz NOT NULL DEFAULT now(),

    PRIMARY KEY (plan_id, version),
    CONSTRAINT empire_plan_versions_archetype CHECK
    (
        species_archetype IN ('BIOLOGICAL', 'LITHOID', 'MACHINE')
        AND (secondary_species_archetype IS NULL OR secondary_species_archetype IN ('BIOLOGICAL', 'LITHOID', 'MACHINE'))
    ),
    CONSTRAINT empire_plan_versions_strategy_shape CHECK
    (
        jsonb_typeof(strategy -> 'traditions') = 'array'
        AND jsonb_typeof(strategy -> 'ascension_perks') = 'array'
    )
);

CREATE INDEX IF NOT EXISTS empire_plan_versions_civics_idx ON empire_plan_versions USING gin (civics);
