-- Searches a game's saved chats: questions and replies whose text matches every word of p_query
-- (stemmed, so "colonize" finds "colonizing"), best matches first. ts_headline returns the matching
-- passage with the hits marked [like this], so the AI can quote what was decided.
CREATE OR REPLACE FUNCTION fn_search_chat_entries(p_game_id bigint, p_query text, p_limit integer DEFAULT 10)
RETURNS TABLE
(
    conversation_id bigint,
    title           text,
    kind            chat_entry_kind,
    game_date       stellaris_date,
    created_at      timestamptz,
    excerpt         text,
    rank            real
)
LANGUAGE plpgsql
STABLE
AS $$
DECLARE
    v_query tsquery;
BEGIN
    -- websearch_to_tsquery accepts anything typed ("quoted phrases", -excluded) without syntax errors.
    v_query := websearch_to_tsquery('english', coalesce(p_query, ''));
    IF numnode(v_query) = 0 THEN
        RETURN;
    END IF;

    RETURN QUERY
    SELECT c.conversation_id, c.title, e.kind, e.game_date, e.created_at,
           ts_headline('english', e.text, v_query,
                       'StartSel=[, StopSel=], MaxWords=40, MinWords=15, MaxFragments=2, FragmentDelimiter=" … "'),
           ts_rank_cd(e.tsv, v_query)
    FROM chat_entries AS e
    JOIN chat_conversations AS c ON c.conversation_id = e.conversation_id
    WHERE c.game_id = p_game_id
      AND e.kind IN ('user', 'assistant')
      AND e.tsv @@ v_query
    ORDER BY 7 DESC, 5 DESC
    LIMIT p_limit;
END;
$$;
