using StellarisAssistant.Parser.GameData;

namespace StellarisAssistant.Parser.Tests;

public class GameFilesTests
{
  [Fact]
  public void Reads_job_strata_from_top_level_and_inline_categories()
  {
    var files = GameFiles.FromText(
      popJobs: "miner = {\n\tcategory = worker\n\tresources = { category = planet_jobs }\n}\n" +
               "clerk = {\n\tinline_script = {\n\t\tCATEGORY = worker_alt\n\t}\n}\n" +
               "odd = {\n\tinline_script = {\n\t\tcategory = planet_buildings\n\t}\n}\n",
      deposits: string.Empty);

    Assert.Equal("worker", files.JobStratum("miner"));
    Assert.Equal("worker_alt", files.JobStratum("clerk"));
    Assert.Null(files.JobStratum("odd"));
  }

  [Fact]
  public void Reads_blocker_deposits()
  {
    var files = GameFiles.FromText(
      popJobs: string.Empty,
      deposits: "d_crater = {\n\tcategory = deposit_cat_blockers\n}\nd_rich_mountain = {\n\tcategory = deposit_cat_minerals\n}\n");

    Assert.True(files.HasBlockerList);
    Assert.True(files.IsBlockerDeposit("d_crater"));
    Assert.False(files.IsBlockerDeposit("d_rich_mountain"));
  }

  [Fact]
  public void Finds_the_game_root_from_the_localisation_folder()
  {
    var root = Directory.CreateTempSubdirectory("stellaris-game");
    try
    {
      Directory.CreateDirectory(Path.Combine(root.FullName, "common"));
      var english = Directory.CreateDirectory(Path.Combine(root.FullName, "localisation", "english"));

      Assert.Equal(root.FullName, GameFiles.FindGameRoot(english.FullName));
      Assert.Equal(root.FullName, GameFiles.FindGameRoot(root.FullName));
    }
    finally
    {
      root.Delete(recursive: true);
    }
  }
}
