-- How a snapshot is stored. C#: StellarisAssistant.Core.SnapshotKind.
--   bookmark: the full extracted state, every N in-game years
--   delta:    a JSON Merge Patch (RFC 7386) against the previous save's state
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'snapshot_kind') THEN
        CREATE TYPE snapshot_kind AS ENUM ('bookmark', 'delta');
    END IF;
END
$$;
