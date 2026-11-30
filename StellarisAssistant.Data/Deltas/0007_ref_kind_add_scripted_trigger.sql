-- Phase 6: scripted triggers join the reference data, for the rules engine (Types/0004_ref_kind.sql).
ALTER TYPE ref_kind ADD VALUE IF NOT EXISTS 'scripted_trigger';
