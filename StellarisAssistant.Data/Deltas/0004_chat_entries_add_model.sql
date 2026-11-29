-- Phase 5: replies record their model, for the token budget and usage by model.
ALTER TABLE chat_entries ADD COLUMN IF NOT EXISTS model text;
CREATE INDEX IF NOT EXISTS chat_entries_usage_idx ON chat_entries (created_at) WHERE input_tokens IS NOT NULL OR output_tokens IS NOT NULL;
