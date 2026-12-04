-- Removes the advisor docs whose files are no longer in the folder: every doc not named in p_keep goes,
-- with its sections (ON DELETE CASCADE). <> ALL (array) is true for a name in none of the array's slots.
CREATE OR REPLACE PROCEDURE sp_remove_guide_docs
(
    p_keep text[]
)
LANGUAGE sql
AS $$
    DELETE FROM guide_docs AS d WHERE d.file_name <> ALL (p_keep);
$$;
