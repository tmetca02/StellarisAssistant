-- A saved chat's entries in order, as the panel shows them.
CREATE OR REPLACE FUNCTION fn_get_chat_entries(p_conversation_id bigint)
RETURNS TABLE
(
    seq           integer,
    kind          chat_entry_kind,
    text          text,
    tool_calls    jsonb,
    input_tokens  bigint,
    output_tokens bigint,
    game_date     stellaris_date,
    created_at    timestamptz
)
LANGUAGE sql
STABLE
AS $$
    SELECT e.seq, e.kind, e.text, e.tool_calls, e.input_tokens, e.output_tokens, e.game_date, e.created_at
    FROM chat_entries AS e
    WHERE e.conversation_id = p_conversation_id
    ORDER BY e.seq;
$$;
