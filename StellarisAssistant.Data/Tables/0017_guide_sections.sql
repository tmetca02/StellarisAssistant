-- The advisor docs split into sections for search: a heading and the text under it, cut into pieces of
-- a few thousand characters (a long table keeps its header row in every piece). The AI's search_guides
-- tool searches these by words and meaning, like ref_items (see fn_search_guide_sections_hybrid).
--
-- page is the wiki page a ref-* library section comes from (each page opens with an HTML comment:
-- title, wiki version tag, outdated flag), heading the path of headings above the text
-- ("Biological traits › Basic traits"). tsv weighs the page and headings above the body.
-- position orders the sections within their doc; a re-import replaces a changed doc's sections, keeping
-- the embedding of any section whose text didn't change.
CREATE TABLE IF NOT EXISTS guide_sections
(
    guide_section_id     bigint   GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    guide_doc_id         bigint   NOT NULL REFERENCES guide_docs (guide_doc_id) ON DELETE CASCADE,
    position             integer  NOT NULL,
    page                 text     NOT NULL DEFAULT '',
    heading              text     NOT NULL DEFAULT '',
    wiki_version         text,
    potentially_outdated boolean  NOT NULL DEFAULT false,
    body                 text     NOT NULL,
    embedding            vector,
    embedding_model      text,
    tsv                  tsvector GENERATED ALWAYS AS
    (
        setweight(to_tsvector('english'::regconfig, page || ' ' || heading), 'A')
        || setweight(to_tsvector('english'::regconfig, body), 'B')
    ) STORED,

    CONSTRAINT guide_sections_doc_position_key UNIQUE (guide_doc_id, position)
);

CREATE INDEX IF NOT EXISTS guide_sections_tsv_idx ON guide_sections USING gin (tsv);
