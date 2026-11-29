-- Memories a game's chats see: the all-games ones and that game's own, newest first. With p_game_id
-- NULL (Settings), every memory, each with the game it belongs to. p_query, when given, keeps those
-- matching every word (stemmed).
CREATE OR REPLACE FUNCTION fn_get_ai_memories(p_game_id bigint DEFAULT NULL, p_query text DEFAULT NULL, p_limit integer DEFAULT 200)
RETURNS TABLE
(
    memory_id         bigint,
    game_id           bigint,
    game_name         text,
    content           text,
    created_game_date stellaris_date,
    created_at        timestamptz,
    updated_at        timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT m.memory_id, m.game_id, g.empire_name, m.content, m.created_game_date, m.created_at, m.updated_at
    FROM ai_memories AS m
    LEFT JOIN games AS g ON g.game_id = m.game_id
    WHERE (p_game_id IS NULL OR m.game_id IS NULL OR m.game_id = p_game_id)
      AND (nullif(trim(coalesce(p_query, '')), '') IS NULL OR m.tsv @@ websearch_to_tsquery('english', p_query))
    ORDER BY m.updated_at DESC, m.memory_id DESC
    LIMIT p_limit;
$$;
