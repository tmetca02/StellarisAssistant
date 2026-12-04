-- Adds top-level sections to a game's latest stored save, for a save re-read by a newer version of the
-- app that extracts sections the stored state doesn't have (adaptive_evolution, say). p_sections is an
-- object of whole sections ({"adaptive_evolution": {...}, "schema_version": 3}); jsonb || replaces or adds
-- top-level keys. It goes into both current_state and that date's snapshot payload, so a rebuilt history
-- has the whole section too: a later delta then patches a complete section, not a missing one. Only acts
-- when p_game_date is the current state's date.
CREATE OR REPLACE PROCEDURE sp_add_state_sections
(
    p_game_id   bigint,
    p_game_date stellaris_date,
    p_sections  jsonb
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE current_state AS c
    SET state      = c.state || p_sections,
        updated_at = now()
    WHERE c.game_id = p_game_id AND c.game_date = p_game_date;

    IF FOUND THEN
        UPDATE snapshots AS s
        SET payload = s.payload || p_sections
        WHERE s.game_id = p_game_id AND s.game_date = p_game_date;
    END IF;
END;
$$;
