-- Phase 6: traditions and ascension perks join the reference data (Types/0004_ref_kind.sql).
-- ADD VALUE IF NOT EXISTS is a no-op once the value is there. A value added this way can't be used in
-- the same transaction, which is fine: the runner runs each script on its own, and the reference
-- import comes later.
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'tradition_tree';
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'tradition';
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'ascension_perk';
