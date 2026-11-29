-- Appends one turn to a saved chat, in one transaction: the entries the panel shows and the messages
-- the model saw, each as a JSON array, numbered on after what's already stored.
--   p_entries:  [{"kind","text","tool_calls","input_tokens","output_tokens","model","game_date"}]
--   p_messages: [{"role","message"}], message being the serialized ChatMessage
-- jsonb_array_elements ... WITH ORDINALITY numbers the array's elements (1, 2, ...) as they're read.
-- The conversation row is locked first, so two turns can't take the same numbers.
CREATE OR REPLACE PROCEDURE sp_append_chat_turn
(
    p_conversation_id bigint,
    p_entries         jsonb,
    p_messages        jsonb  DEFAULT '[]'::jsonb,
    p_input_tokens    bigint DEFAULT 0,
    p_output_tokens   bigint DEFAULT 0
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_entry_seq   integer;
    v_message_seq integer;
BEGIN
    PERFORM 1 FROM chat_conversations AS c WHERE c.conversation_id = p_conversation_id FOR UPDATE;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Chat % doesn''t exist.', p_conversation_id USING ERRCODE = 'no_data_found';
    END IF;

    SELECT coalesce(max(e.seq), 0) INTO v_entry_seq FROM chat_entries AS e WHERE e.conversation_id = p_conversation_id;
    SELECT coalesce(max(m.seq), 0) INTO v_message_seq FROM chat_messages AS m WHERE m.conversation_id = p_conversation_id;

    INSERT INTO chat_entries (conversation_id, seq, kind, text, tool_calls, input_tokens, output_tokens, model, game_date)
    SELECT p_conversation_id,
           v_entry_seq + x.ord::integer,
           (x.value ->> 'kind')::chat_entry_kind,
           coalesce(x.value ->> 'text', ''),
           coalesce(x.value -> 'tool_calls', '[]'::jsonb),
           (x.value ->> 'input_tokens')::bigint,
           (x.value ->> 'output_tokens')::bigint,
           x.value ->> 'model',
           (x.value ->> 'game_date')::stellaris_date
    FROM jsonb_array_elements(coalesce(p_entries, '[]'::jsonb)) WITH ORDINALITY AS x(value, ord);

    INSERT INTO chat_messages (conversation_id, seq, role, message)
    SELECT p_conversation_id, v_message_seq + x.ord::integer, x.value ->> 'role', x.value -> 'message'
    FROM jsonb_array_elements(coalesce(p_messages, '[]'::jsonb)) WITH ORDINALITY AS x(value, ord);

    UPDATE chat_conversations AS c
    SET input_tokens  = c.input_tokens + coalesce(p_input_tokens, 0),
        output_tokens = c.output_tokens + coalesce(p_output_tokens, 0),
        updated_at    = now()
    WHERE c.conversation_id = p_conversation_id;
END;
$$;
