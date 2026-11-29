-- Deletes a saved chat; its entries and messages go with it (ON DELETE CASCADE).
CREATE OR REPLACE PROCEDURE sp_delete_chat_conversation(p_conversation_id bigint)
LANGUAGE sql
AS $$
    DELETE FROM chat_conversations WHERE conversation_id = p_conversation_id;
$$;
