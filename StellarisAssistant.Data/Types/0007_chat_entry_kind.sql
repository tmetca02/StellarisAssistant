-- What a chat entry is, as the panel shows it. C#: StellarisAssistant.Core.ChatEntryKind.
--   user:      the player's question
--   assistant: the AI's reply
--   notice:    the app's note (a model rejected the tools, a reply was stopped)
--   error:     a request that failed
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'chat_entry_kind') THEN
        CREATE TYPE chat_entry_kind AS ENUM ('user', 'assistant', 'notice', 'error');
    END IF;
END
$$;
