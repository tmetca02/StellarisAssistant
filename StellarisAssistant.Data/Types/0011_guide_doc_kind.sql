-- What an advisor doc is. C#: StellarisAssistant.Core.GuideDocKind.
--   guide:   a synthesis doc (economy, empire design, version changes...): mechanics and strategy
--   wiki:    a ref-* library of cleaned wiki pages: exact stats, tables, event options
--   lessons: the player's own heuristics from finished games
--   plan:    an empire plan the player wrote for a past game
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'guide_doc_kind') THEN
        CREATE TYPE guide_doc_kind AS ENUM ('guide', 'wiki', 'lessons', 'plan');
    END IF;
END
$$;
