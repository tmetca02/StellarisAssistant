using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Saves;

/// <summary>
/// A loaded save. The gamestate text is indexed by top-level section when loaded, and each section is
/// parsed the first time it's asked for, then cached. Thread-safe.
/// </summary>
/// <remarks>
/// Since 4.5, a planet record is a thin shell: its colony data (pops, jobs, districts, stability, housing)
/// lives in the <c>colony</c> section and points back with <c>carrier.reference</c>, and a country's
/// <c>owned_planets</c> holds colony ids. Follow
/// <c>country.owned_planets</c> → <c>colony</c> → <c>carrier.reference</c> → <c>planets.planet</c>.
/// </remarks>
public sealed partial class SaveGame
{
  private readonly string _gamestate;
  private readonly Dictionary<string, List<TextSpan>> _index;
  private readonly Dictionary<string, ClausewitzNode?> _sections = new(StringComparer.Ordinal);
  private readonly Lock _gate = new();
  private string? _playerCountryId;

  private SaveGame(SaveFileInfo? file, string gamestate, ClausewitzNode? meta)
  {
    File = file;
    _gamestate = gamestate;
    Meta = meta;
    _index = ClausewitzParser.IndexTopLevel(gamestate);
  }

  /// <summary>The file it was loaded from; null when built from text.</summary>
  public SaveFileInfo? File { get; }

  /// <summary>The save's <c>meta</c> entry (name, date, version, flag), when present.</summary>
  public ClausewitzNode? Meta { get; }

  /// <summary>Top-level section names in the gamestate.</summary>
  public IReadOnlyCollection<string> SectionNames => _index.Keys;

  public string Date => Scalar("date");
  public string Name => Scalar("name");

  /// <summary>The game's version text, e.g. <c>Corona Borealis v4.6.0</c>.</summary>
  public string VersionText => Scalar("version");

  /// <summary>The numeric game version (4.6.0), or null if the version text has none.</summary>
  public Version? GameVersion => ParseGameVersion(VersionText);

  // ---------------------------------------------------------------- Loading

  public static SaveGame Load(string path) => Load(SaveFileInfo.FromPath(path));

  /// <summary>Reads a .sav: a zip with <c>gamestate</c> and <c>meta</c> entries, or (older saves) plain text.</summary>
  public static SaveGame Load(SaveFileInfo file)
  {
    ArgumentNullException.ThrowIfNull(file);

    ZipArchive archive;
    try
    {
      archive = ZipFile.OpenRead(file.Path);
    }
    catch (InvalidDataException ex)
    {
      return LoadPlainText(file, ex);
    }

    using (archive)
    {
      var gamestate = ReadEntry(archive, "gamestate")
        ?? throw new SaveFormatException($"'{file.Path}' has no gamestate entry.");
      EnsureText(gamestate, file.Path);

      var metaText = ReadEntry(archive, "meta");
      var meta = metaText is null ? null : ClausewitzParser.Parse(metaText);
      return new SaveGame(file, gamestate, meta);
    }
  }

  /// <summary>Loads on a worker thread: reading and indexing a late-game save takes a moment.</summary>
  public static Task<SaveGame> LoadAsync(SaveFileInfo file, CancellationToken cancellationToken = default) =>
    Task.Run(() => Load(file), cancellationToken);

  /// <summary>Builds a save from gamestate (and optional meta) text. For tests and tools.</summary>
  public static SaveGame FromText(string gamestate, string? meta = null)
  {
    ArgumentNullException.ThrowIfNull(gamestate);
    return new SaveGame(null, gamestate, meta is null ? null : ClausewitzParser.Parse(meta));
  }

  private static SaveGame LoadPlainText(SaveFileInfo file, InvalidDataException zipError)
  {
    var bytes = global::System.IO.File.ReadAllBytes(file.Path); // global:: because this class has a System(id) method and a File property
    if (bytes is [(byte)'P', (byte)'K', ..])
    {
      throw new SaveFormatException($"'{file.Path}' is a damaged zip.", zipError);
    }

    var text = DecodeUtf8(bytes);
    EnsureText(text, file.Path);
    return new SaveGame(file, text, null);
  }

  private static string? ReadEntry(ZipArchive archive, string name)
  {
    var entry = archive.GetEntry(name);
    if (entry is null)
    {
      return null;
    }

    using var stream = entry.Open();
    using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
    return reader.ReadToEnd();
  }

  private static string DecodeUtf8(byte[] bytes)
  {
    using var reader = new StreamReader(new MemoryStream(bytes), Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
    return reader.ReadToEnd();
  }

  private static void EnsureText(string gamestate, string path)
  {
    if (gamestate.StartsWith("SAV0", StringComparison.Ordinal) || (gamestate.Length > 0 && gamestate[0] < '\t'))
    {
      throw new SaveFormatException($"'{path}' is in the binary save format; only text saves can be read.");
    }
  }

  // ---------------------------------------------------------------- Sections

  /// <summary>
  /// A top-level section, parsed on first use (first occurrence if the key repeats). A block section's
  /// node holds its children; a scalar section's node holds the value, quotes removed. Null if absent.
  /// </summary>
  public ClausewitzNode? Section(string key)
  {
    lock (_gate)
    {
      if (_sections.TryGetValue(key, out var cached))
      {
        return cached;
      }

      ClausewitzNode? node = null;
      if (_index.TryGetValue(key, out var spans) && spans.Count > 0)
      {
        var span = spans[0];
        if (span.Length >= 2 && _gamestate[span.Start] == '{')
        {
          node = ClausewitzParser.Parse(_gamestate, span.Start + 1, span.End - 1);
        }
        else
        {
          var value = _gamestate.AsSpan(span.Start, span.Length).Trim().Trim('"').ToString();
          node = new ClausewitzNode(string.Empty, value, isBlock: false);
        }

        node.Key = key;
      }

      _sections[key] = node;
      return node;
    }
  }

  /// <summary>A scalar top-level value (date, version, name), or "".</summary>
  public string Scalar(string key) => Section(key)?.Value ?? string.Empty;

  /// <summary>The human player's country id ("0" unless the save says otherwise).</summary>
  public string PlayerCountryId
  {
    get
    {
      if (_playerCountryId is not null)
      {
        return _playerCountryId;
      }

      var id = "0";
      foreach (var player in Section("player")?.Blocks() ?? [])
      {
        var country = player.Str("country");
        if (country.Length > 0)
        {
          id = country;
          break;
        }
      }

      return _playerCountryId = id;
    }
  }

  // ---------------------------------------------------------------- Lookups by id

  public ClausewitzNode? Country(string id) => Section("country")?.Get(id);
  public ClausewitzNode? Colony(string id) => Section("colony")?.Get(id);
  public ClausewitzNode? Planet(string id) => Section("planets")?.Path("planet", id);
  public ClausewitzNode? Leader(string id) => Section("leaders")?.Get(id);
  public ClausewitzNode? Ship(string id) => Section("ships")?.Get(id);
  public ClausewitzNode? Fleet(string id) => Section("fleet")?.Get(id);
  public ClausewitzNode? System(string id) => Section("galactic_object")?.Get(id);
  public ClausewitzNode? Species(string id) => Section("species_db")?.Get(id);
  public ClausewitzNode? District(string id) => Section("districts")?.Get(id);
  public ClausewitzNode? Zone(string id) => Section("zones")?.Get(id);
  public ClausewitzNode? Building(string id) => Section("buildings")?.Get(id);
  public ClausewitzNode? PopGroup(string id) => Section("pop_groups")?.Get(id);
  public ClausewitzNode? PopJob(string id) => Section("pop_jobs")?.Get(id);
  public ClausewitzNode? Deposit(string id) => Section("deposit")?.Get(id);
  public ClausewitzNode? ShipDesign(string id) => Section("ship_design")?.Get(id);

  // ---------------------------------------------------------------- Helpers

  internal static Version? ParseGameVersion(string versionText)
  {
    var match = VersionPattern().Match(versionText);
    if (!match.Success)
    {
      return null;
    }

    var major = int.Parse(match.Groups[1].Value);
    var minor = int.Parse(match.Groups[2].Value);
    return match.Groups[3].Success ? new Version(major, minor, int.Parse(match.Groups[3].Value)) : new Version(major, minor);
  }

  [GeneratedRegex(@"v?(\d+)\.(\d+)(?:\.(\d+))?")]
  private static partial Regex VersionPattern();
}
