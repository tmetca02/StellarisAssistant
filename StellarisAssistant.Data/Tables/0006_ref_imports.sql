-- Which reference file each game version was imported from, so startup only re-imports when the
-- file the app ships with has changed.
CREATE TABLE IF NOT EXISTS ref_imports
(
    game_version text        NOT NULL PRIMARY KEY,
    content_hash text        NOT NULL,
    item_count   integer     NOT NULL,
    imported_at  timestamptz NOT NULL DEFAULT now()
);
