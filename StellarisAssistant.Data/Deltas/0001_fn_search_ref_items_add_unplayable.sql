-- fn_search_ref_items gained p_include_unplayable. A new argument list makes a new function (an overload)
-- rather than replacing the old one, so drop the old signature; Functions/ then creates the new one.
-- Safe on every run: once the old signature is gone, this finds nothing to drop.
DROP FUNCTION IF EXISTS fn_search_ref_items(text, text, ref_kind, integer);
