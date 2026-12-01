-- What a reference item is. C#: StellarisAssistant.Core.RefKind.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'ref_kind') THEN
        CREATE TYPE ref_kind AS ENUM ('species_trait', 'civic', 'origin', 'ethic', 'authority', 'technology',
                                      'tradition_tree', 'tradition', 'ascension_perk', 'scripted_trigger',
                                      'event_chain', 'special_project', 'archaeology_site', 'astral_rift', 'event');
    END IF;
END
$$;
