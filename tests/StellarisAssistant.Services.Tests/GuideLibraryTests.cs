using System.IO.Compression;
using System.Text;
using StellarisAssistant.Core;
using StellarisAssistant.Services.Agent;
using StellarisAssistant.Services.Guides;

namespace StellarisAssistant.Services.Tests;

public class GuideLibraryTests
{
  private const string Library = """
    # Stellaris 4.5.2 Reference Library — Biological & machine species traits

    Cleaned copies of Stellaris wiki pages.

    ---

    <!-- page: Biological traits | wiki version tag: 4.5 | potentially outdated: false | DLC: Aquatics, BioGenesis -->
    # Biological traits
    Biological traits are available for species with the Organic primary trait.
    ## Basic traits
    #### Positive phenotype traits
    Empires with the Evolutionary Predators origin can obtain these traits via the Adaptive Evolution situation.
    ## Origin traits
    Malleable Genes comes with Evolutionary Predators.

    <!-- page: Machine traits | wiki version tag: 4.3 | potentially outdated: true | DLC: Synthetic Dawn -->
    # Machine traits
    ## Basic traits
    Machine traits are for robots.
    """;

  [Fact]
  public void Splits_a_wiki_library_by_page_and_heading()
  {
    var doc = GuideChunker.Split("ref-species-traits.md", Library);

    Assert.Equal("Stellaris 4.5.2 Reference Library — Biological & machine species traits", doc.Title);
    Assert.Equal(GuideDocKind.Wiki, doc.Kind);

    // The intro before the first page, then the page's own text, a nested heading, a sibling, the next page.
    Assert.Equal(5, doc.Sections.Count);
    Assert.Equal(("", ""), (doc.Sections[0].Page, doc.Sections[0].Heading));

    var intro = doc.Sections[1];
    Assert.Equal(("Biological traits", "", "4.5", false), (intro.Page, intro.Heading, intro.WikiVersion, intro.PotentiallyOutdated));

    var phenotype = doc.Sections[2];
    Assert.Equal("Basic traits › Positive phenotype traits", phenotype.Heading);
    Assert.Contains("Adaptive Evolution", phenotype.Body);
    Assert.Equal("Origin traits", doc.Sections[3].Heading); // a sibling heading replaces the deeper ones

    var machine = doc.Sections[4];
    Assert.Equal(("Machine traits", "Basic traits", "4.3", true), (machine.Page, machine.Heading, machine.WikiVersion, machine.PotentiallyOutdated));
  }

  [Fact]
  public void Cuts_a_long_table_and_repeats_its_header_row()
  {
    var rows = Enumerable.Range(1, 120).Select(i => $"| Trait {i} | +{i}% something useful for the empire | 2 |");
    var markdown = "# Guide\n## Traits\nIntro line.\n| Trait | Effects | Cost |\n" + string.Join('\n', rows) + "\nAfter the table.";

    var sections = GuideChunker.Split("03-empire-design.md", markdown).Sections;

    Assert.True(sections.Count > 1);
    Assert.All(sections, s => Assert.True(s.Body.Length <= GuideChunker.MaxChars));
    Assert.All(sections.Skip(1).Where(s => s.Body.Contains("| Trait 1")), s => Assert.StartsWith("| Trait | Effects | Cost |", s.Body));
    Assert.Contains(sections, s => s.Body.Contains("| Trait 120 |"));
    Assert.Equal(GuideDocKind.Guide, GuideChunker.KindOf("03-empire-design.md"));
  }

  [Fact]
  public void Cuts_a_line_longer_than_a_section()
  {
    var line = string.Join(' ', Enumerable.Repeat("word", 2000));
    var sections = GuideChunker.Split("x.md", "# X\n## Long\n" + line).Sections;

    Assert.True(sections.Count >= 3);
    Assert.All(sections, s => Assert.True(s.Body.Length <= GuideChunker.MaxChars));
  }

  [Theory]
  [InlineData("ref-tech.md", GuideDocKind.Wiki)]
  [InlineData("11-lessons-learned.md", GuideDocKind.Lessons)]
  [InlineData("17-lessons-concord-iv.md", GuideDocKind.Lessons)]
  [InlineData("16-empire-plan-ufp.md", GuideDocKind.Plan)]
  [InlineData("10-strategy-playbook.md", GuideDocKind.Guide)]
  public void Tells_the_kinds_apart_by_file_name(string fileName, GuideDocKind kind) =>
    Assert.Equal(kind, GuideChunker.KindOf(fileName));

  [Fact]
  public void Reads_loose_and_zipped_docs_and_the_loose_one_wins()
  {
    var folder = Directory.CreateTempSubdirectory("advisor-docs").FullName;
    try
    {
      File.WriteAllText(Path.Combine(folder, "01-guide.md"), "# Loose");
      File.WriteAllText(Path.Combine(folder, "notes.txt"), "not a doc");
      using (var zip = ZipFile.Open(Path.Combine(folder, "docs.zip"), ZipArchiveMode.Create))
      {
        void Add(string name, string text)
        {
          using var writer = new StreamWriter(zip.CreateEntry(name).Open(), Encoding.UTF8);
          writer.Write(text);
        }

        Add("claude/01-guide.md", "# Zipped");
        Add("claude/ref-tech.md", "# Tech");
        Add("__MACOSX/claude/._ref-tech.md", "junk");
      }

      var files = GuideFolder.Read(folder);

      Assert.Equal(["01-guide.md", "ref-tech.md"], files.Select(f => f.FileName));
      Assert.Equal("# Loose", Encoding.UTF8.GetString(files[0].Content));
      Assert.Equal("docs.zip › claude/ref-tech.md", files[1].Source);
    }
    finally
    {
      Directory.Delete(folder, recursive: true);
    }
  }

  [Fact]
  public async Task The_ai_tool_returns_sections_with_where_they_come_from()
  {
    var guides = new FakeGuides();
    var tools = new GameTools(7, null!, null!, null!, null!, null!, null!, null!) { Guides = guides };

    var found = Assert.Single(await tools.SearchGuidesAsync("adaptive evolution", "wiki", limit: 20));

    Assert.Equal(("Traits library", "wiki", "Biological traits", "Basic traits", "4.5", false), (found.Doc, found.Kind, found.Page, found.Section, found.WikiVersion, found.PotentiallyOutdated));
    Assert.Equal((GuideDocKind.Wiki, 8), (guides.LastKind, guides.LastLimit));
    await Assert.ThrowsAsync<ArgumentException>(() => tools.SearchGuidesAsync("x", "manual"));
    Assert.Empty(await new GameTools(7, null!, null!, null!, null!, null!, null!, null!).SearchGuidesAsync("x"));
  }

  private sealed class FakeGuides : IGuideLibraryService
  {
    public GuideDocKind? LastKind { get; private set; }
    public int LastLimit { get; private set; }

    public Task<IReadOnlyList<GuideSearchResult>> SearchAsync(
      string query, float[]? queryEmbedding, string? model, GuideDocKind? kind = null, int limit = 6, CancellationToken cancellationToken = default)
    {
      (LastKind, LastLimit) = (kind, limit);
      return Task.FromResult<IReadOnlyList<GuideSearchResult>>(
      [
        new(1, "ref-species-traits.md", "Traits library", GuideDocKind.Wiki, "Biological traits", "Basic traits", "4.5", false, "Adaptive Evolution...", 0.03f, "text"),
      ]);
    }

    public Task<GuideImportResult> ImportFolderAsync(string folder, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public Task<IReadOnlyList<GuideDocInfo>> GetDocsAsync(string? model = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public Task<IReadOnlyList<GuideTextToEmbed>> GetSectionsToEmbedAsync(string model, int limit = 32, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public Task SaveEmbeddingsAsync(string model, IReadOnlyList<(long Id, float[] Vector)> embeddings, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public Task<GuideEmbeddingStatus> GetEmbeddingStatusAsync(string model, CancellationToken cancellationToken = default) => throw new NotSupportedException();
  }
}
