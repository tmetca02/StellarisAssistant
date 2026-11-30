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

### Hybrid search (embeddings)

When an embedding model is set in Settings, the app embeds every item in the background
(`fn_get_ref_items_to_embed` → the embedding server → `sp_save_ref_embeddings`, 64 at a time) into
`ref_items.embedding`, a pgvector `vector` with no fixed dimension, plus `embedding_model`. Only
vectors from the same model are compared, so changing the model re-embeds everything, and a
re-import that rewords an item clears its embedding. Without a dimension there's no HNSW index; one
version's ~1,500 items are scanned exactly in a few milliseconds, so none is needed.
`fn_get_ref_embedding_status` reports progress with `count(*) FILTER (WHERE ...)`.

`fn_search_ref_items_hybrid`, used by the AI's `search_reference` tool, fuses two ranked lists with
reciprocal rank fusion (each adds `1 / (60 + position)`):

- by text: any of the query's words (`plainto_tsquery` with its `&` swapped for `|`), so a question
  such as "which trait helps food production" still matches;
- by meaning: the nearest items by cosine distance (`<=>`) to the query's embedding.

Vectors travel as text (`[0.1,-0.2,...]`, pgvector's input format) and are cast in SQL, so the client
needs no vector type. The Reference page keeps the prefix search, which suits typing a name.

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

Every delta is kept: a bookmark (every `BookmarkEveryYears`, default 10) only starts a new chain, so a
rebuild never applies more than one decade of deltas. Games stored before deltas were kept (they were
deleted when the next bookmark landed) have only their bookmarks for those decades; the board's
timeline offers just the years that still have a stored state (`fn_get_snapshots`).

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

## Alerts

After each stored save, the ingester runs the built-in detectors (`StellarisAssistant.Rules/Alerts`)
over the new state and the one before it, and passes every condition found to `sp_apply_alerts` as one
JSON array. Each condition has a **fingerprint** naming what it's about (`runway:minerals`,
`stability:<colony id>`, `claims:<country id>`). The procedure:

1. wakes snoozed alerts whose `snoozed_until` date has come,
2. `MERGE`s the conditions into `alerts`: a fingerprint with an unresolved alert updates it (an
   acknowledged alert that got more severe reopens); a new one inserts an open alert,
3. resolves every unresolved alert the save no longer reports.

`alerts_live_fingerprint_key` is a **partial unique index** (`WHERE status <> 'resolved'`): one
unresolved alert per fingerprint, while resolved history can repeat it any number of times.
`sp_set_alert_status` is the player's side (acknowledge, snooze until a date, reopen). Detectors get
the live fingerprints too, for hysteresis: a raised alert holds until its figure clears by a margin,
so a value hovering at a threshold doesn't raise and resolve on alternate saves.

Detectors only see other empires through the intel filter (`StellarisAssistant.Rules/Intel`): fleet,
economy and tech power stay hidden below the intel the game needs to show them.

### Alert rules

`alert_rules` holds structured rules the AI drafts in chat (`propose_alert_rule`) and the player
approves. A definition is JSON (`StellarisAssistant.Core.AlertRuleDefinition`): a subject (`empire` or
`planet`), a metric (`StellarisAssistant.Rules.AlertRules.RuleMetrics`), a comparison and threshold, an
optional `clear_at` (hysteresis) and `sustained` (must also hold at the previous save). Only the
player's own empire can be watched, so a rule can't get round the intel filter.

A proposal is validated and replayed over the stored metrics first (the dry run, kept in
`alert_rules.dry_run`), then stored as `proposed`; it runs only once the player approves it
(`sp_set_alert_rule_status`). Active rules run beside the built-in detectors after each save; their
alerts carry `alerts.rule_id` and are fingerprinted per rule (and per colony), so switching a rule off
resolves them at the next save. `alert_rules_live_name_key` is an expression index: one live rule per
name (case-insensitive) in each scope, with all-games rules (`game_id` NULL) sharing one scope.

## Token usage

Each reply in `chat_entries` records its tokens and `model`. `fn_get_token_usage` sums them per
calendar month in the player's time zone (`created_at AT TIME ZONE p_time_zone`) with
`GROUP BY ROLLUP (month, model)`: one pass gives each model's row and a total row per month, which
`GROUPING(model) = 1` marks. The partial index `chat_entries_usage_idx` holds only rows with tokens.
The chat checks the month's total against the monthly budget before every question.

## Empire plans

`empire_plans` holds one row per plan: a `template`, or a `run` started from one for a game
(`plan_kind`). What a plan says lives in `empire_plan_versions`, one row per saved version and never
updated, so the history is a lookup. The design is typed columns with `text[]` arrays for traits,
ethics and civics (a GIN index on civics answers `civics @> ARRAY['civic_x']`). Ethics, authority,
civics and origin are the empire's; name, archetype (BIOLOGICAL, LITHOID or MACHINE, held to those by
a CHECK) and traits are the founder species', with a second set of species columns for the second
starting species some origins and civics add (null without one). The strategy is jsonb:
ordered tradition trees with their picks, and ordered ascension perks, each with a note. A CHECK keeps
both lists arrays.

- `sp_save_plan` adds the next version, or nothing when the content equals the latest version: a
  row comparison with `IS NOT DISTINCT FROM`, which treats two nulls as equal.
- `sp_start_plan_run` copies a template's latest version into a new run with `INSERT ... SELECT` and
  links it to the game.
- A game follows one run at a time: the partial unique index `empire_plans_one_run_per_game` allows
  any number of archived runs per game, but only one that isn't. Starting or linking another run
  archives the old one first.
- `fn_get_plans` and `fn_get_game_plan` pick each plan's newest version with `LATERAL ... ORDER BY
  version DESC LIMIT 1`. The board's Plan tab reads `fn_get_game_plan`.

Tradition trees, traditions and ascension perks are reference data too (`ref_kind` gained three
values in `Deltas/0005`), so the plan editor and the Plan tab name them and show their effects.

The editor checks designs with the rules engine in StellarisAssistant.Rules (`Design/`), which reads
the definitions `fn_get_ref_definitions` returns. It fetches several kinds in one call with
`kind = ANY (p_kinds)`, where `p_kinds` is a `ref_kind[]`.

