-- When the founder species of an Evolutionary Predators game gained each trait, found by comparing the
-- founder's traits between consecutive stored saves (the save itself keeps no roll history). One row
-- per trait: the earliest save it was seen in, so a re-run over the stored saves (the backfill) only
-- ever moves a date earlier. run_count is num_evopred_situations_ran at that save; by_roll is true
-- when it went up since the previous save, i.e. the trait came from an Adaptive Evolution roll rather
-- than an event or a tradition.
CREATE TABLE IF NOT EXISTS evolution_gains
(
    game_id   bigint         NOT NULL REFERENCES games (game_id) ON DELETE CASCADE,
    trait_key text           NOT NULL,
    game_date stellaris_date NOT NULL,
    run_count integer        NOT NULL,
    by_roll   boolean        NOT NULL,

    CONSTRAINT evolution_gains_pkey PRIMARY KEY (game_id, trait_key)
);
