using System.Reflection;

namespace StellarisAssistant.Data.Tests;

public class EmbeddedScriptTests
{
    private static readonly string[] Folders = ["Types", "Tables", "Deltas", "Functions", "Procedures", "Seed"];

    private static IReadOnlyList<string> ScriptNames() =>
        Assembly.Load("StellarisAssistant.Data")
            .GetManifestResourceNames()
            .Select(n => n.Replace('\\', '/'))
            .ToList();

    [Fact]
    public void Every_script_is_embedded_under_a_known_folder()
    {
        var names = ScriptNames();

        Assert.NotEmpty(names);
        Assert.All(names, n =>
        {
            Assert.EndsWith(".sql", n);
            Assert.Contains(n.Split('/')[0], Folders);
        });
    }

    [Fact]
    public void Starter_scripts_are_embedded()
    {
        var names = ScriptNames();

        Assert.Contains("Types/0001_game_status.sql", names);
        Assert.Contains("Tables/0000_extensions.sql", names);
        Assert.Contains("Tables/0001_games.sql", names);
        Assert.Contains("Functions/fn_get_games.sql", names);
        Assert.Contains("Procedures/sp_upsert_game.sql", names);
    }
}
