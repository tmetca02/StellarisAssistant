using System.IO.Compression;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

public class SaveGameTests
{
  private const string Gamestate = """
    version="Corona Borealis v4.6.0"
    name="Borg Collective III"
    date="2261.03.01"
    player={ { name="unnamed" country=0 } }
    country={ 0={ name={ key="Borg Collective" } capital=7 } 3={ name={ key="Reyenne Alliance" } } }
    colony={ 21={ carrier={ reference=7 } } }
    planets={ planet={ 7={ name={ key="Unimatrix Prime" } } } }
    """;

  [Fact]
  public void Reads_scalar_sections()
  {
    var save = SaveGame.FromText(Gamestate);

    Assert.Equal("2261.03.01", save.Date);
    Assert.Equal("Borg Collective III", save.Name);
    Assert.Equal("Corona Borealis v4.6.0", save.VersionText);
    Assert.Equal(new Version(4, 6, 0), save.GameVersion);
  }

  [Fact]
  public void Looks_up_records_by_id()
  {
    var save = SaveGame.FromText(Gamestate);

    Assert.Equal("0", save.PlayerCountryId);
    Assert.Equal(7, save.Country("0")!.Int("capital"));
    Assert.Equal("7", save.Colony("21")!.Path("carrier", "reference")!.Value);
    Assert.Equal("Unimatrix Prime", save.Planet("7")!.Path("name", "key")!.Value);
    Assert.Null(save.Fleet("1"));
  }

  [Fact]
  public void Parses_each_section_once()
  {
    var save = SaveGame.FromText(Gamestate);

    Assert.Same(save.Section("country"), save.Section("country"));
    Assert.Null(save.Section("not_a_section"));
  }

  [Theory]
  [InlineData("Cygnus v4.5.2", "4.5.2")]
  [InlineData("v4.6", "4.6")]
  [InlineData("no version here", null)]
  public void Finds_the_numeric_game_version(string text, string? expected)
  {
    Assert.Equal(expected is null ? null : Version.Parse(expected), SaveGame.ParseGameVersion(text));
  }

  [Fact]
  public void Loads_a_zipped_save_with_its_meta()
  {
    var folder = Directory.CreateTempSubdirectory("stellaris-assistant-tests");
    try
    {
      var campaign = Directory.CreateDirectory(Path.Combine(folder.FullName, "borgcollective3_123"));
      var path = Path.Combine(campaign.FullName, "ironman.sav");
      using (var archive = ZipFile.Open(path, ZipArchiveMode.Create))
      {
        Write(archive, "gamestate", Gamestate);
        Write(archive, "meta", "version=\"Corona Borealis v4.6.0\" name=\"Borg Collective III\" date=\"2261.03.01\"");
      }

      var file = Assert.Single(SaveFiles.Find(folder.FullName));
      var save = SaveGame.Load(file);

      Assert.Equal("borgcollective3_123", file.Campaign);
      Assert.True(file.IsIronman);
      Assert.Equal("2261.03.01", save.Date);
      Assert.Equal("Borg Collective III", save.Meta!.Str("name"));
    }
    finally
    {
      folder.Delete(recursive: true);
    }
  }

  [Fact]
  public void Rejects_binary_saves()
  {
    var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.sav");
    try
    {
      using (var archive = ZipFile.Open(path, ZipArchiveMode.Create))
      {
        Write(archive, "gamestate", "SAV0\u0001binary");
      }

      Assert.Throws<SaveFormatException>(() => SaveGame.Load(path));
    }
    finally
    {
      File.Delete(path);
    }
  }

  private static void Write(ZipArchive archive, string name, string content)
  {
    using var writer = new StreamWriter(archive.CreateEntry(name).Open());
    writer.Write(content);
  }
}
