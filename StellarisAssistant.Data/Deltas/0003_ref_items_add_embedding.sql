-- Phase 5: ref_items gains an embedding for hybrid search (see Tables/0005_ref_items.sql).
-- ADD COLUMN IF NOT EXISTS makes this a no-op on databases created with the columns.
ALTER TABLE ref_items ADD COLUMN IF NOT EXISTS embedding vector;
ALTER TABLE ref_items ADD COLUMN IF NOT EXISTS embedding_model text;
