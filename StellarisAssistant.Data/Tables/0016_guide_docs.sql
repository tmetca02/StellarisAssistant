-- The advisor docs imported from the player's Advisor Docs folder (markdown files, loose or in a zip):
-- one row per file. content_hash is the file's SHA-256, so a re-import skips files that haven't changed.
-- Not tied to a game version: the docs carry their own version tags (see guide_sections.wiki_version).
CREATE TABLE IF NOT EXISTS guide_docs
(
    guide_doc_id  bigint         GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    file_name     text           NOT NULL,
    title         text           NOT NULL,
    kind          guide_doc_kind NOT NULL,
    content_hash  text           NOT NULL,
    section_count integer        NOT NULL DEFAULT 0,
    imported_at   timestamptz    NOT NULL DEFAULT now(),

    CONSTRAINT guide_docs_file_name_key UNIQUE (file_name)
);
