-- The last p_limit model messages of a saved chat, oldest first: what a reopened chat sends back to
-- the model as its history.
CREATE OR REPLACE FUNCTION fn_get_chat_messages(p_conversation_id bigint, p_limit integer DEFAULT 200)
RETURNS TABLE
(
    seq     integer,
    role    text,
    message jsonb
)
LANGUAGE sql
STABLE
AS $$
    SELECT recent.seq, recent.role, recent.message
    FROM (SELECT m.seq, m.role, m.message
          FROM chat_messages AS m
          WHERE m.conversation_id = p_conversation_id
          ORDER BY m.seq DESC
          LIMIT p_limit) AS recent
    ORDER BY recent.seq;
$$;
