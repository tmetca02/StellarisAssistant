-- The latest state of each game: what the live board reads, and the base the next delta is
-- computed against. Rebuilt by sp_save_snapshot on every save, so it never needs a history replay.
CREATE TABLE IF NOT EXISTS current_state
(
    game_id            bigint         NOT NULL PRIMARY KEY REFERENCES games (game_id) ON DELETE CASCADE,
    snapshot_id        bigint         NOT NULL,
    game_date          stellaris_date NOT NULL,
    last_bookmark_date stellaris_date NOT NULL,
    state              jsonb          NOT NULL,
    updated_at         timestamptz    NOT NULL DEFAULT now()
);
