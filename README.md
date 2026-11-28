# Stellaris Assistant

A Windows desktop companion for Stellaris, built to run on a second monitor beside the game. It watches
your save folder, keeps a history of every save in PostgreSQL, and shows a live sector board, alerts and
an Empire Library, with an optional AI assistant in chat.

It's also a hands-on PostgreSQL project: stored procedures and functions, enums, idempotent schema
scripts, pgvector, and a provider-neutral data layer that can also talk to SQL Server for comparison.

> **Status:** early development (Phase 0 to 1 of the development plan). The app shell, solution layout,
> build script and database layer are in place; save ingestion, the sector board and the AI features
> are still to come.

Each release supports one Stellaris version. This line supports **Stellaris 4.6.x**.

## Requirements

- Windows 10 or 11
- .NET 10 SDK, and Visual Studio 2026 (or another IDE that opens `.slnx` solutions)
- PostgreSQL, installed locally, with the **pgvector** extension. On Windows, pgvector isn't included
  in the standard installer: build it from source with `nmake` and the Visual Studio C++ build tools,
  following the pgvector instructions.
- Stellaris 4.6.x, for real save games

## Getting started

1. Clone the repository and open `StellarisAssistant.slnx`.
2. Make sure PostgreSQL is running and pgvector is installed.
3. Set the database password (and anything else that differs from the defaults) in your user settings
   file, `%LocalAppData%\StellarisAssistant\settings.json`:

   ```json
   {
     "Database": {
       "Password": "your-postgres-password"
     }
   }
   ```

4. Run `StellarisAssistant.App`. On startup it creates the `stellaris_assistant` database if it's
   missing and applies every script in `StellarisAssistant.Data`.

## Solution layout

| Project | Purpose |
| --- | --- |
| `StellarisAssistant.App` | WPF host with BlazorWebView: generic host, dependency injection, background services |
| `StellarisAssistant.UI` | Shared Blazor components (also served to the tablet page later) |
| `StellarisAssistant.Core` | Domain model and enums shared by every layer |
| `StellarisAssistant.Database` | The database facade: connections, commands, retries, transactions, runtime provider switching |
| `StellarisAssistant.Data` | SQL only, the equivalent of a `.sqlproj`: types, tables, deltas, functions, procedures, seed data |
| `StellarisAssistant.Parser` | Stellaris save (`.sav`) parser |
| `StellarisAssistant.Rules` | Alert detectors and the empire-design rules engine |
| `StellarisAssistant.Board` | Sector board, built from snapshot data without AI |
| `StellarisAssistant.AI` | Chat client abstraction (OpenAI-compatible or Anthropic) and agent tools |
| `StellarisAssistant.Seeder` | Developer tool that seeds reference data from the game files |
| `tests/` | One xUnit v3 test project per library; shared settings in `tests/Directory.Build.props` |

## Configuration

Settings come from `StellarisAssistant.App/appsettings.json`, overridden by the user settings file at
`%LocalAppData%\StellarisAssistant\settings.json`. The user settings file is watched: change the
`Database` section and the app switches to the new connection at runtime, then creates the database
and applies the scripts if needed. No restart is required.

| `Database` setting | Default | Notes |
| --- | --- | --- |
| `Provider` | `PostgreSQL` | `PostgreSQL` or `MSSQL`. The schema scripts are PostgreSQL only. |
| `Host` | `localhost` | |
| `Port` | `0` | 0 = the provider's default (5432 or 1433) |
| `DatabaseName` | `stellaris_assistant` | Lower-case letters, digits and underscores |
| `Username` | `postgres` | SQL Server: leave empty for Windows authentication |
| `Password` | | Keep it in the user settings file, not in `appsettings.json` |
| `SSLOption` | `Prefer` | `Disable`, `Prefer` or `Require` |
| `MaxRetryAttempts` | `3` | Retries after a transient error |
| `RetryBaseDelay` | `00:00:00.200` | Doubles on each retry |

## Database conventions

All data access goes through stored routines. Services pass a routine name and its parameters; no SQL
lives in the C# layer.

```csharp
var command = _database.CreateCommand("fn_get_games");   // CommandType.TableDirect is the default
command.AddParameter("p_status", status);
await using var reader = await _database.ExecuteReaderAsync(command, cancellationToken);
```

| `CommandType` | Use for | PostgreSQL runs | SQL Server runs |
| --- | --- | --- | --- |
| `TableDirect` (default) | Reads (`fn_*` functions) | `SELECT * FROM fn_x(p_a => @p_a)` | the stored procedure |
| `StoredProcedure` | Writes (`sp_*` procedures) | `CALL sp_x(p_a => @p_a)` | the stored procedure |
| `Text` | Raw SQL (avoid in services) | unchanged | unchanged |

Parameter names must match the routine's parameter names. Schema changes follow the rules in
[`StellarisAssistant.Data/README.md`](StellarisAssistant.Data/README.md): `Tables/` is the source of
truth, every change also gets an idempotent script in `Deltas/`, and lists the code owns are
PostgreSQL enums mirrored by C# enums in Core.

## Building a release

```powershell
.\build.ps1                                     # build, test, publish to artifacts\, tag the commit
.\build.ps1 -DeployPath E:\Apps\StellarisAssistant
.\build.ps1 -SkipTests -NoTag
```

Versions are `<Stellaris version>.<build>`, for example `4.6.0.1`. The Stellaris version comes from
`StellarisVersion` in `Directory.Build.props`; the build number is the next `v4.6.0.N` git tag.
Builds from a working tree with uncommitted changes are versioned `4.6.0.0-dev` and never tagged.
Tags are created locally; push them yourself.

When a new Stellaris version ships, a developer updates the parser and reference data, changes
`StellarisVersion`, and releases a new line (for example 4.7.0.1).

## Tests

```powershell
dotnet test StellarisAssistant.slnx
```

Database integration tests will use a throwaway database on the local server, created and dropped
per run.
