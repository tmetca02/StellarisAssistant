using System.Data.Common;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace StellarisAssistant.Database.Scripts;

/// <summary>A script embedded in StellarisAssistant.Data, e.g. Folder "Tables", Name "0001_games.sql".</summary>
internal sealed record SqlScript(string Folder, string Name, string Sql)
{
  public override string ToString() => $"{Folder}/{Name}";
}

/// <summary>
/// Applies the embedded scripts from StellarisAssistant.Data in folder order, then by file name.
/// Every script is idempotent, so the whole set runs on every startup; nothing records what ran.
/// </summary>
internal sealed class ScriptRunner(ILogger logger)
{
  public static readonly string[] FolderOrder = ["Types", "Tables", "Deltas", "Functions", "Procedures", "Seed"];

  private const string DataAssemblyName = "StellarisAssistant.Data";

  public static IReadOnlyList<SqlScript> LoadScripts()
  {
    var assembly = Assembly.Load(DataAssemblyName);
    var scripts = new List<SqlScript>();

    foreach (var resource in assembly.GetManifestResourceNames())
    {
      var path = resource.Replace('\\', '/');
      if (!path.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
      {
        continue;
      }

      var slash = path.IndexOf('/');
      var folder = slash < 0 ? string.Empty : path[..slash];
      if (Array.IndexOf(FolderOrder, folder) < 0)
      {
        throw new InvalidOperationException($"Database script '{path}' isn't in a known folder ({string.Join(", ", FolderOrder)}).");
      }

      using var stream = assembly.GetManifestResourceStream(resource)
        ?? throw new InvalidOperationException($"Couldn't read embedded script '{path}'.");
      using var reader = new StreamReader(stream);
      scripts.Add(new SqlScript(folder, path[(slash + 1)..], reader.ReadToEnd()));
    }

    return scripts
      .OrderBy(s => Array.IndexOf(FolderOrder, s.Folder))
      .ThenBy(s => s.Name, StringComparer.Ordinal)
      .ToList();
  }

  public async Task<int> RunAsync(DbConnection connection, CancellationToken cancellationToken)
  {
    var scripts = LoadScripts();

    foreach (var script in scripts)
    {
      logger.LogDebug("Applying database script {Script}", script);

      await using var command = connection.CreateCommand();
      command.CommandText = script.Sql;
      try
      {
        await command.ExecuteNonQueryAsync(cancellationToken);
      }
      catch (DbException ex)
      {
        var message = ex is PostgresException postgres ? postgres.MessageText : ex.Message;
        throw new InvalidOperationException($"Database script {script} failed: {message}", ex);
      }
    }

    logger.LogInformation("Applied {Count} database scripts", scripts.Count);
    return scripts.Count;
  }
}
