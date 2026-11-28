-- An in-game date as the save writes it: 'YYYY.MM.DD'. Not PostgreSQL's date type, because the
-- Stellaris calendar has twelve 30-day months (2261.02.30 is a real game date, and not a real one).
-- Zero-padded text sorts in date order, so <, >, ORDER BY and btree indexes all work as expected.
-- A domain is the base type plus a CHECK: text values (and text parameters) convert to it implicitly.
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'stellaris_date') THEN
        CREATE DOMAIN stellaris_date AS text
            CHECK (VALUE ~ '^[0-9]{4}\.(0[1-9]|1[0-2])\.(0[1-9]|[12][0-9]|30)$');
    END IF;
END
$$;
