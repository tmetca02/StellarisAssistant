-- Every ingested save of a game: bookmarks (full state) and the deltas between them.
-- Rebuilding a date = nearest bookmark at or before it + its deltas in date order (fn_get_state_at),
-- like a full backup plus its log backups. Every delta is kept; each bookmark starts a new chain.
--
-- Hash-partitioned on game_id so one game's history stays together and queries prune to one
-- partition. Hash needs no DDL per game; list partitions would. The modulus is fixed once data
-- exists (changing it means rebuilding the table), so 8 leaves room.
--
-- Unique and primary keys on a partitioned table must include the partition key, hence (game_id, ...).
-- (Identity columns on a partitioned table need PostgreSQL 17 or later.)
CREATE TABLE IF NOT EXISTS snapshots
(
    game_id          bigint         NOT NULL REFERENCES games (game_id) ON DELETE CASCADE,
    snapshot_id      bigint         GENERATED ALWAYS AS IDENTITY,
    game_date        stellaris_date NOT NULL,
    kind             snapshot_kind  NOT NULL,
    -- The bookmark this delta's chain starts from. Null for a bookmark (it is its own base).
    base_snapshot_id bigint,
    payload          jsonb          NOT NULL,
    created_at       timestamptz    NOT NULL DEFAULT now(),

    CONSTRAINT snapshots_pkey PRIMARY KEY (game_id, snapshot_id),
    -- One snapshot per in-game date: a re-saved date is a duplicate, not a new row.
    CONSTRAINT snapshots_game_date_key UNIQUE (game_id, game_date)
) PARTITION BY HASH (game_id);

DO $$
BEGIN
    FOR i IN 0..7 LOOP
        EXECUTE format(
            'CREATE TABLE IF NOT EXISTS %I PARTITION OF snapshots FOR VALUES WITH (MODULUS 8, REMAINDER %s)',
            'snapshots_p' || i, i);
    END LOOP;
END
$$;
