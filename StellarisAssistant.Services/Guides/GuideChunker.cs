using System.Text;
using System.Text.RegularExpressions;
using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Guides;

/// <summary>One searchable piece of an advisor doc: the text under a heading, or part of it.</summary>
/// <param name="Page">The wiki page it comes from (ref-* libraries), or empty.</param>
/// <param name="Heading">The headings above it, outermost first: "Basic traits › Positive phenotype traits".</param>
/// <param name="WikiVersion">The page's wiki version tag ("4.5"), or null.</param>
/// <param name="PotentiallyOutdated">The wiki flags the page as possibly out of date.</param>
public sealed record GuideSection(string Page, string Heading, string? WikiVersion, bool PotentiallyOutdated, string Body);

/// <summary>An advisor doc split for search.</summary>
public sealed record GuideDocument(string FileName, string Title, GuideDocKind Kind, IReadOnlyList<GuideSection> Sections);

/// <summary>
/// Splits an advisor doc (markdown) into sections: a section is the text under one heading. The ref-*
/// libraries hold many wiki pages, each opening with a comment such as
/// <c>&lt;!-- page: Biological traits | wiki version tag: 4.5 | potentially outdated: false | DLC: ... --&gt;</c>,
/// which every section of the page carries. A section longer than <see cref="MaxChars"/> is cut at line
/// ends, and a table cut in two repeats its header row, so each piece still says what its columns are.
/// </summary>
public static partial class GuideChunker
{
  /// <summary>About a page of text: small enough to embed, big enough to keep a table's rows together.</summary>
  public const int MaxChars = 3000;

  private const string Separator = " › ";

  [GeneratedRegex(@"^<!--\s*page:\s*(?<title>.*?)\s*\|\s*wiki version tag:\s*(?<version>[^|]*?)\s*\|\s*potentially outdated:\s*(?<outdated>\w+)[^>]*-->\s*$")]
  private static partial Regex PageComment();

  [GeneratedRegex(@"^(?<level>#{1,6})\s+(?<text>.+?)\s*#*\s*$")]
  private static partial Regex HeadingLine();

  /// <summary>ref-* files are wiki libraries; lessons-learned and empire plans are the player's; the rest are guides.</summary>
  public static GuideDocKind KindOf(string fileName)
  {
    var name = Path.GetFileNameWithoutExtension(fileName).ToLowerInvariant();
    return name.StartsWith("ref-", StringComparison.Ordinal) ? GuideDocKind.Wiki
      : name.Contains("lessons", StringComparison.Ordinal) ? GuideDocKind.Lessons
      : name.Contains("empire-plan", StringComparison.Ordinal) ? GuideDocKind.Plan
      : GuideDocKind.Guide;
  }

  public static GuideDocument Split(string fileName, string markdown)
  {
    var sections = new List<GuideSection>();
    string? title = null;
    var page = string.Empty;
    string? version = null;
    var outdated = false;
    var headings = new List<(int Level, string Text)>();
    var body = new List<string>();
    var inFence = false;

    void Flush()
    {
      var heading = string.Join(Separator, headings
        .Select(h => h.Text)
        .Where(t => !string.Equals(t, page, StringComparison.OrdinalIgnoreCase) && !string.Equals(t, title, StringComparison.Ordinal)));
      foreach (var piece in Pieces(body))
      {
        sections.Add(new GuideSection(page, heading, version, outdated, piece));
      }

      body.Clear();
    }

    foreach (var raw in markdown.Replace("\r\n", "\n").Split('\n'))
    {
      var line = raw.TrimEnd();
      if (line.StartsWith("```", StringComparison.Ordinal))
      {
        inFence = !inFence;
      }

      if (!inFence && PageComment().Match(line) is { Success: true } comment)
      {
        Flush();
        page = comment.Groups["title"].Value;
        version = comment.Groups["version"].Value is { Length: > 0 } v ? v : null;
        outdated = comment.Groups["outdated"].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
        headings.Clear();
        continue;
      }

      if (!inFence && HeadingLine().Match(line) is { Success: true } heading)
      {
        Flush();
        var level = heading.Groups["level"].Value.Length;
        var text = heading.Groups["text"].Value.Trim();
        if (level == 1 && title is null && page.Length == 0)
        {
          title = text; // the doc's own title, not a section
          continue;
        }

        headings.RemoveAll(h => h.Level >= level);
        headings.Add((level, text));
        continue;
      }

      body.Add(line);
    }

    Flush();
    return new GuideDocument(fileName, title ?? Path.GetFileNameWithoutExtension(fileName), KindOf(fileName), sections);
  }

  /// <summary>The section's text in pieces of at most <see cref="MaxChars"/>; none when it's blank or only rules.</summary>
  private static IEnumerable<string> Pieces(List<string> lines)
  {
    var text = string.Join('\n', lines).Trim();
    if (text.Length == 0 || text.Split('\n').All(l => l.Trim() is "" or "---" or "***"))
    {
      yield break;
    }

    if (text.Length <= MaxChars)
    {
      yield return text;
      yield break;
    }

    var piece = new StringBuilder();
    string? tableHeader = null;
    var previousWasRow = false;
    foreach (var line in text.Split('\n'))
    {
      var isRow = line.StartsWith('|');
      if (isRow && !previousWasRow)
      {
        tableHeader = line; // the first row of a table is its header
      }
      else if (!isRow)
      {
        tableHeader = null;
      }

      previousWasRow = isRow;
      foreach (var part in Wrap(line))
      {
        if (piece.Length > 0 && piece.Length + part.Length + 1 > MaxChars)
        {
          yield return piece.ToString().Trim();
          piece.Clear();
          if (isRow && tableHeader is not null && !ReferenceEquals(tableHeader, line))
          {
            piece.Append(tableHeader).Append('\n');
          }
        }

        piece.Append(part).Append('\n');
      }
    }

    if (piece.ToString().Trim() is { Length: > 0 } rest)
    {
      yield return rest;
    }
  }

  /// <summary>A line longer than a piece (a wide table row) cut at spaces.</summary>
  private static IEnumerable<string> Wrap(string line)
  {
    var limit = MaxChars - 400; // room for a repeated header
    if (line.Length <= limit)
    {
      yield return line;
      yield break;
    }

    var start = 0;
    while (start < line.Length)
    {
      var length = Math.Min(limit, line.Length - start);
      if (start + length < line.Length && line.LastIndexOf(' ', start + length - 1, length) is var space && space > start)
      {
        length = space - start;
      }

      yield return line.Substring(start, length).Trim();
      start += length;
    }
  }
}
