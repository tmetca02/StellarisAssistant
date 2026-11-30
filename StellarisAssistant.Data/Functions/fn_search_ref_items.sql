-- Searches one game version's reference data. Every word of p_query must match as a prefix, so results
-- narrow as the user types ("mach int" finds Machine Intelligence). Ranked by
-- ts_rank_cd over the weighted tsv, with names that are or start with the query first. An empty query
-- lists everything by name. Scripted triggers (rules-engine plumbing) only come up when asked for by kind. Civics and origins the empire designer never offers (playable = no) are
-- left out unless p_include_unplayable. Definitions aren't returned here: fn_get_ref_item has them.
CREATE OR REPLACE FUNCTION fn_search_ref_items
(
    p_game_version       text,
    p_query              text     DEFAULT NULL,
    p_kind               ref_kind DEFAULT NULL,
    p_limit              integer  DEFAULT 50,
    p_include_unplayable boolean  DEFAULT false
)
RETURNS TABLE
(
    ref_item_id bigint,
    kind        ref_kind,
    key         text,
    name        text,
    description text,
    details     jsonb,
    rank        real
)
LANGUAGE plpgsql
STABLE
AS $$
DECLARE
    v_words  text[];
    v_phrase text;
    v_query  tsquery;
    v_term   tsquery;
BEGIN
    -- Words only (letters and digits), so nothing the user types can break the tsquery syntax.
    SELECT array_agg(w) INTO v_words
    FROM regexp_split_to_table(lower(coalesce(p_query, '')), '[^[:alnum:]]+') AS w
    WHERE w <> '';

    IF v_words IS NULL THEN
        RETURN QUERY
        SELECT r.ref_item_id, r.kind, r.key, r.name, r.description, r.details, 0::real
        FROM ref_items AS r
        WHERE r.game_version = p_game_version
          AND (r.kind = p_kind OR (p_kind IS NULL AND r.kind <> 'scripted_trigger'))
          AND (p_include_unplayable OR coalesce(r.details ->> 'playable', 'yes') <> 'no')
        ORDER BY r.name, r.key
        LIMIT p_limit;
        RETURN;
    END IF;

    -- Each word is a prefix, matched stemmed ('english': "materialists" finds "materialist") or as
    -- typed ('simple', which keeps stop words and key fragments).
    FOR i IN 1 .. cardinality(v_words) LOOP
        v_term := to_tsquery('english', quote_literal(v_words[i]) || ':*')
               || to_tsquery('simple', quote_literal(v_words[i]) || ':*');
        v_query := CASE WHEN v_query IS NULL THEN v_term ELSE v_query && v_term END;
    END LOOP;

    v_phrase := array_to_string(v_words, ' ');

    -- Column references are qualified, and ORDER BY uses positions: rank, kind, name... are also this
    -- function's OUT parameters, which plpgsql would otherwise substitute into the query.
    RETURN QUERY
    SELECT r.ref_item_id, r.kind, r.key, r.name, r.description, r.details,
           (ts_rank_cd(r.tsv, v_query)
            + CASE WHEN lower(r.name) = v_phrase THEN 1
                   WHEN lower(r.name) LIKE v_phrase || '%' THEN 0.5
                   ELSE 0 END)::real
    FROM ref_items AS r
    WHERE r.game_version = p_game_version
      AND (r.kind = p_kind OR (p_kind IS NULL AND r.kind <> 'scripted_trigger'))
      AND (p_include_unplayable OR coalesce(r.details ->> 'playable', 'yes') <> 'no')
      AND r.tsv @@ v_query
    ORDER BY 7 DESC, 4, 3
    LIMIT p_limit;
END;
$$;
