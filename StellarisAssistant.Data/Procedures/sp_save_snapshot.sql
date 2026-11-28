-- Stores one ingested save and refreshes current_state, in the caller's transaction.
--
--   bookmark: p_payload is the full state. Deltas before it are deleted (rolled up).
--   delta:    p_payload is a merge patch against current_state. p_previous_date must be the date of
--             the state the patch was computed against; if another save got in first, this fails
--             rather than applying the patch to the wrong base.
--
-- A date that's already stored is a duplicate (the game re-saved the same day): nothing changes and
-- the existing snapshot_id comes back. Saves older than current_state are refused; reloading an
-- earlier save (a branched timeline) isn't handled yet.
CREATE OR REPLACE PROCEDURE sp_save_snapshot
(
    p_game_id           bigint,
    p_game_date         stellaris_date,
    p_kind              snapshot_kind,
    p_payload           jsonb,
    p_previous_date     stellaris_date DEFAULT NULL,
    INOUT p_snapshot_id bigint DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_current     current_state%ROWTYPE;
    v_has_current boolean;
    v_base        bigint;
BEGIN
    SELECT s.snapshot_id INTO p_snapshot_id
    FROM snapshots AS s
    WHERE s.game_id = p_game_id AND s.game_date = p_game_date;

    IF FOUND THEN
        RETURN;
    END IF;

    -- Lock this game's current state so two ingests of the same game run one after the other.
    SELECT * INTO v_current FROM current_state AS c WHERE c.game_id = p_game_id FOR UPDATE;
    v_has_current := FOUND;

    IF v_has_current AND p_game_date < v_current.game_date THEN
        RAISE EXCEPTION 'Save date % is older than the current state (%) of game %', p_game_date, v_current.game_date, p_game_id
            USING ERRCODE = 'data_exception';
    END IF;

    IF p_kind = 'bookmark' THEN
        INSERT INTO snapshots (game_id, game_date, kind, payload)
        VALUES (p_game_id, p_game_date, p_kind, p_payload)
        RETURNING snapshot_id INTO p_snapshot_id;

        DELETE FROM snapshots AS s
        WHERE s.game_id = p_game_id AND s.kind = 'delta' AND s.game_date < p_game_date;

        INSERT INTO current_state AS c (game_id, snapshot_id, game_date, last_bookmark_date, state)
        VALUES (p_game_id, p_snapshot_id, p_game_date, p_game_date, p_payload)
        ON CONFLICT (game_id) DO UPDATE
            SET snapshot_id        = EXCLUDED.snapshot_id,
                game_date          = EXCLUDED.game_date,
                last_bookmark_date = EXCLUDED.last_bookmark_date,
                state              = EXCLUDED.state,
                updated_at         = now();
        RETURN;
    END IF;

    -- Delta.
    IF NOT v_has_current THEN
        RAISE EXCEPTION 'Game % has no state yet; its first snapshot must be a bookmark', p_game_id
            USING ERRCODE = 'data_exception';
    END IF;

    IF p_previous_date IS DISTINCT FROM v_current.game_date THEN
        RAISE EXCEPTION 'Delta for game % was computed against %, but the current state is %', p_game_id, p_previous_date, v_current.game_date
            USING ERRCODE = 'serialization_failure';
    END IF;

    SELECT s.snapshot_id INTO v_base
    FROM snapshots AS s
    WHERE s.game_id = p_game_id AND s.kind = 'bookmark' AND s.game_date <= p_game_date
    ORDER BY s.game_date DESC
    LIMIT 1;

    INSERT INTO snapshots (game_id, game_date, kind, base_snapshot_id, payload)
    VALUES (p_game_id, p_game_date, p_kind, v_base, p_payload)
    RETURNING snapshot_id INTO p_snapshot_id;

    UPDATE current_state AS c
    SET snapshot_id = p_snapshot_id,
        game_date   = p_game_date,
        state       = fn_jsonb_merge_patch(c.state, p_payload),
        updated_at  = now()
    WHERE c.game_id = p_game_id;
END;
$$;
