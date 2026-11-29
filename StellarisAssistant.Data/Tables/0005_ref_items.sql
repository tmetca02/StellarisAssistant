-- Game reference data, per game version: traits, civics, origins, ethics, authorities, technologies.
-- Written by sp_import_ref_items from the reference file StellarisAssistant.Seeder makes for each release.
--
-- tsv is a stored generated column, so the search index never drifts from the text: the name weighs
-- most (A), then the description (B), then the key's words (C, 'simple' so "auth_machine" stays as is).
-- Generated columns need IMMUTABLE expressions, hence the explicit regconfig casts.
-- embedding is the item's meaning as a vector (pgvector), for hybrid search (fn_search_ref_items_hybrid).
-- It has no fixed dimension because the model is the player's choice (nomic-embed-text gives 768,
-- text-embedding-3-small 1536); embedding_model says which model made it, and only vectors from the
-- same model are ever compared. Without a dimension there's no HNSW index, and none is needed: one
-- version's few thousand items are scanned exactly in milliseconds. A re-import that changes an item's
-- name or description clears its embedding, so it's embedded again.
CREATE TABLE IF NOT EXISTS ref_items
(
    ref_item_id  bigint   GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    game_version text     NOT NULL,
    kind         ref_kind NOT NULL,
    key          text     NOT NULL,
    name         text     NOT NULL,
    description  text     NOT NULL DEFAULT '',
    -- Simple fields (cost, opposites, area, tier...), for display and filters.
    details      jsonb    NOT NULL DEFAULT '{}',
    -- The full definition as ClausewitzJson entries, for the rules engine. Null for technologies.
    definition   jsonb,
    embedding       vector,
    embedding_model text,
    tsv          tsvector GENERATED ALWAYS AS
    (
        setweight(to_tsvector('english'::regconfig, name), 'A')
        || setweight(to_tsvector('english'::regconfig, description), 'B')
        || setweight(to_tsvector('simple'::regconfig, replace(key, '_', ' ')), 'C')
    ) STORED,

    CONSTRAINT ref_items_version_kind_key_key UNIQUE (game_version, kind, key)
);

CREATE INDEX IF NOT EXISTS ref_items_tsv_idx ON ref_items USING gin (tsv);
