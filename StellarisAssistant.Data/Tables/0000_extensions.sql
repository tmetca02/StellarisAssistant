-- Extensions the schema depends on. Runs before any table.
-- pgvector must be installed on the server first (on Windows, built from source with nmake).
CREATE EXTENSION IF NOT EXISTS vector;
