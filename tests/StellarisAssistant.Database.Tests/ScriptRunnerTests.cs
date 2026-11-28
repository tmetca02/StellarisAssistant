using StellarisAssistant.Database.Scripts;

namespace StellarisAssistant.Database.Tests;

public class ScriptRunnerTests
{
  [Fact]
  public void Scripts_load_in_folder_order_then_by_name()
  {
    var scripts = ScriptRunner.LoadScripts();

    Assert.NotEmpty(scripts);

    var folderIndexes = scripts.Select(s => Array.IndexOf(ScriptRunner.FolderOrder, s.Folder)).ToList();
    Assert.Equal(folderIndexes.Order().ToList(), folderIndexes);

    foreach (var folder in scripts.GroupBy(s => s.Folder))
    {
      var names = folder.Select(s => s.Name).ToList();
      Assert.Equal(names.Order(StringComparer.Ordinal).ToList(), names);
    }
  }

  [Fact]
  public void Enum_types_come_before_the_tables_that_use_them()
  {
    var scripts = ScriptRunner.LoadScripts().Select(s => s.ToString()).ToList();

    Assert.True(
      scripts.IndexOf("Types/0001_game_status.sql") < scripts.IndexOf("Tables/0001_games.sql"),
      "game_status must exist before the games table is created.");
  }
}
