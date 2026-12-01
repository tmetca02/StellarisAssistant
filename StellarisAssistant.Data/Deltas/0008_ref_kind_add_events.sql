-- Event knowledge joins the reference data, for the AI (Types/0004_ref_kind.sql). In this order, after
-- scripted_trigger, as in StellarisAssistant.Core.RefKind.
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'event_chain';
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'special_project';
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'archaeology_site';
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'astral_rift';
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'event';
