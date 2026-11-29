# StellarisAssistant.Data

SQL only. Every `.sql` file here is embedded in the assembly and applied by the runner in
`StellarisAssistant.Database` on **every startup**, in this order:

| Order | Folder | Holds | Rule |
| --- | --- | --- | --- |
| 1 | `Types/` | Enum types | Source of truth for each enum's values. `CREATE TYPE` guarded by a `DO` block (it has no `IF NOT EXISTS`). |
| 2 | `Tables/` | Extensions and tables | Source of truth. `CREATE ... IF NOT EXISTS`. Numbered so dependencies come first. |
| 3 | `Deltas/` | Changes to existing tables | Idempotent and safe to re-run. Numbered for order only; nothing records that a delta ran. |
| 4 | `Functions/` | Reads (`fn_*`) | `CREATE OR REPLACE FUNCTION`, set-returning (`RETURNS TABLE`). |
| 5 | `Procedures/` | Writes (`sp_*`) | `CREATE OR REPLACE PROCEDURE`, called with `CALL`. |
| 6 | `Seed/` | Data the app owns (built-in alert rules, setting defaults) | Idempotent: `INSERT ... ON CONFLICT DO NOTHING` (or `DO UPDATE`). |

Within a folder, files run in ordinal file-name order.

## Changing a table

Do both in the same commit:

1. Edit the table's file in `Tables/` so it shows the new shape (a fresh database is built from it).
2. Add a numbered delta in `Deltas/` that brings an existing database to that shape, guarding every step:

```sql
-- Deltas/0001_add_games_plan_id.sql
ALTER TABLE games ADD COLUMN IF NOT EXISTS plan_id bigint;

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'games_plan_id_fkey') THEN
        ALTER TABLE games
            ADD CONSTRAINT games_plan_id_fkey FOREIGN KEY (plan_id) REFERENCES empire_plans (plan_id);
    END IF;
END
$$;
```

On a fresh database the delta finds nothing to do; on an existing one it applies once and is a
no-op afterward. Renames and data fixes check `information_schema` / `pg_catalog` for the old
shape before acting.

## Enums

Lists the code owns (statuses, kinds, severities) are PostgreSQL enums, each matched by a C#
`enum` in `StellarisAssistant.Core` and mapped with Npgsql's `MapEnum`. Npgsql translates
member names to snake_case (`GameStatus.Archived` = `'archived'`), so keep both lists in the
same order and in step.

- **Add a value:** update the `Types/` file and the C# enum, and add a delta:
  `ALTER TYPE game_status ADD VALUE IF NOT EXISTS 'abandoned' AFTER 'active';`
  A value added in a transaction can't be used until that transaction commits, so a delta
  that adds a value and also updates rows to it must be split in two.
- **Rename a value:** `ALTER TYPE ... RENAME VALUE`, guarded by a check on `pg_enum`.
- **Remove a value:** not supported. Create a new type, convert the column with
  `USING col::text::new_type`, then drop the old type, all in one delta.

## Reference data

`Reference/<major.minor>/ref_items.jsonl` holds the game's traits, civics, origins, ethics,
authorities and technologies for one game version: one JSON object per line, sorted, so a new
version diffs readably. It's written by `StellarisAssistant.Seeder` from the game files and embedded
in this assembly. On startup the app imports it into `ref_items` with `sp_import_ref_items`, but only
when its SHA-256 differs from the last import (`ref_imports`).

When a new game version ships, run the Seeder against it and commit the new file:

```
dotnet run --project StellarisAssistant.Seeder -- "D:\SteamLibrary\steamapps\common\Stellaris"
```

`ref_items.tsv` is a stored generated column (name weighted A, description B, key words C) with a GIN
index; `fn_search_ref_items` matches every word as a prefix.

## Domains

In-game dates use the domain `stellaris_date` (`Types/0003_stellaris_date.sql`): text in the save's
own `YYYY.MM.DD` form with a CHECK. PostgreSQL's `date` can't hold them, because the Stellaris calendar
has twelve 30-day months (2261.02.30 exists). Zero-padded, the text sorts in date order. Text
parameters convert to the domain implicitly, but aggregates such as `max()` return the base type, so
cast the result back (`max(game_date)::stellaris_date`) where a function returns the domain.

## Snapshots

`snapshots` holds bookmarks (the full state) and deltas (JSON Merge Patch, RFC 7386, against the
previous save). `fn_jsonb_merge_patch` applies one patch and the aggregate `agg_jsonb_merge_patch`
folds a series of them, so `fn_get_state_at` rebuilds any date in one query. The C# twin that builds
the patches is `StellarisAssistant.Services.State.JsonMergePatch`.

## Changing a function's return type

`CREATE OR REPLACE` can't change a function's return type or argument types. Add a delta that
drops the old signature first (`DROP FUNCTION IF EXISTS fn_x(text);`); the `Functions/` file then
recreates it.

## Naming

- Tables: plural snake_case (`games`, `snapshot_metrics`), primary key `<singular>_id`.
- Reads: `fn_<verb>_<noun>` (`fn_get_games`). Writes: `sp_<verb>_<noun>` (`sp_upsert_game`).
- Parameters: `p_` prefix. Named constraints: `<table>_<column>_<kind>` (`games_save_folder_key`).
- Enum types: singular snake_case (`game_status`).
- Game reference data is not seeded here; it comes from `StellarisAssistant.Seeder`, per release.
