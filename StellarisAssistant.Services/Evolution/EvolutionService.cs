using System.Data;
using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.Services.Evolution;

internal sealed class EvolutionService(IDatabaseFacade database, ISnapshotService snapshots) : IEvolutionService
{
  public async Task RecordAsync(long gameId, JsonObject? previous, JsonObject current, CancellationToken cancellationToken = default)
  {
    if (previous is null || Founder(current) is not { } now)
    {
      return;
    }

    var before = Founder(previous, now.SpeciesId);
    if (before is null)
    {
      return;
    }

    var gained = Gained(before.Value, now);
    if (gained.Count > 0)
    {
      await SaveAsync(gameId, (string?)current["meta"]?["date"] ?? string.Empty, gained, cancellationToken);
    }
  }

  public async Task<int> BackfillAsync(long gameId, CancellationToken cancellationToken = default)
  {
    var latest = await snapshots.GetCurrentStateAsync(gameId, cancellationToken);
    if (latest is null || Founder(latest.State) is not { } founder)
    {
      return 0;
    }

    var found = 0;
    FounderTraits? before = null;
    foreach (var snapshot in await snapshots.GetSnapshotsAsync(gameId, cancellationToken))
    {
      var state = await snapshots.GetStateAtAsync(gameId, snapshot.GameDate, cancellationToken);
      if (state is null || Founder(state.State, founder.SpeciesId) is not { } now)
      {
        continue;
      }

      if (before is { } previous && Gained(previous, now) is { Count: > 0 } gained)
      {
        await SaveAsync(gameId, snapshot.GameDate, gained, cancellationToken);
        found += gained.Count;
      }

      before = now;
    }

    return found;
  }

  public async Task<IReadOnlyList<EvolutionGain>> GetGainsAsync(long gameId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_evolution_gains");
    command.AddParameter("p_game_id", gameId);

    var gains = new List<EvolutionGain>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      gains.Add(new EvolutionGain(reader.Get<string>("trait_key"), reader.Get<string>("game_date"), reader.Get<int>("run_count"), reader.Get<bool>("by_roll")));
    }

    return gains;
  }

  private async Task SaveAsync(long gameId, string gameDate, IReadOnlyList<(string Trait, int RunCount, bool ByRoll)> gained, CancellationToken cancellationToken)
  {
    var items = new JsonArray(gained.Select(g => (JsonNode)new JsonObject
    {
      ["trait_key"] = g.Trait,
      ["run_count"] = g.RunCount,
      ["by_roll"] = g.ByRoll,
    }).ToArray());

    using var json = JsonDocument.Parse(items.ToJsonString());
    await using var command = database.CreateCommand("sp_record_evolution_gains", CommandType.StoredProcedure);
    command.AddParameter("p_game_id", gameId);
    command.AddParameter("p_game_date", gameDate);
    command.AddParameter("p_items", json);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  internal readonly record struct FounderTraits(string SpeciesId, IReadOnlyList<string> Traits, int RunCount);

  /// <summary>Traits in <paramref name="now"/> that weren't in <paramref name="before"/>, and whether a roll happened between them.</summary>
  internal static IReadOnlyList<(string Trait, int RunCount, bool ByRoll)> Gained(FounderTraits before, FounderTraits now)
  {
    // An unknown run count (-1: a state stored before it was kept) credits no roll.
    var byRoll = before.RunCount >= 0 && now.RunCount > before.RunCount;
    return now.Traits.Except(before.Traits, StringComparer.Ordinal).Select(t => (t, now.RunCount, byRoll)).ToList();
  }

  /// <summary>
  /// The founder species' traits in a state: from its adaptive_evolution section (Evolutionary Predators
  /// games), or, for states stored before that section existed, from the species list by
  /// <paramref name="speciesId"/> (run count -1: unknown).
  /// </summary>
  internal static FounderTraits? Founder(JsonObject state, string? speciesId = null)
  {
    if (state["adaptive_evolution"] is JsonObject evolution && (speciesId is null || (string?)evolution["founder_species_id"] == speciesId))
    {
      return new FounderTraits(
        (string?)evolution["founder_species_id"] ?? string.Empty,
        Strings(evolution["founder_trait_keys"]),
        evolution["run_count"] is JsonValue run && run.TryGetValue(out int count) ? count : -1);
    }

    if (speciesId is not null && state["species"]?[speciesId] is JsonObject species)
    {
      return new FounderTraits(speciesId, Strings(species["trait_keys"]), -1);
    }

    return null;
  }

  private static IReadOnlyList<string> Strings(JsonNode? node) =>
    (node as JsonArray ?? []).Select(n => (string?)n).OfType<string>().ToList();
}
