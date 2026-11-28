-- A game's stored snapshots in date order, without payloads (the timeline).
-- payload_bytes is the stored size: pg_column_size counts jsonb after TOAST compression.
CREATE OR REPLACE FUNCTION fn_get_snapshots(p_game_id bigint)
RETURNS TABLE
(
    snapshot_id      bigint,
    game_date        stellaris_date,
    kind             snapshot_kind,
    base_snapshot_id bigint,
    payload_bytes    integer,
    created_at       timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT s.snapshot_id, s.game_date, s.kind, s.base_snapshot_id, pg_column_size(s.payload), s.created_at
    FROM snapshots AS s
    WHERE s.game_id = p_game_id
    ORDER BY s.game_date;
$$;
