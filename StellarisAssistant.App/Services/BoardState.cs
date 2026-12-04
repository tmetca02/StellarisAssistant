using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.Board;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.Boards;
using StellarisAssistant.Services.Games;
using StellarisAssistant.Services.Ingestion;

namespace StellarisAssistant.App.Services;

/// <summary>
/// The board the app is showing, shared by every view (and later the tablet page). Nothing is shown
/// until the player picks a game on the Games page or a save arrives; a save opens that game's board
/// unless the player has deliberately picked a different one. After each save it rebuilds, at most once every N in-game months
/// (Assistant:RebuildEveryMonths); Rebuild forces it. Picking a year shows that point in history
/// until Live is picked again; saves keep arriving meanwhile, and Live shows the newest.
/// </summary>
public sealed class BoardState(
    IServiceScopeFactory scopes,
    IngestionEvents events,
    IOptionsMonitor<AssistantOptions> options,
    DatabaseReadiness database,
    ILogger<BoardState> logger) : IHostedService
{
    private readonly SemaphoreSlim _build = new(1, 1);
    private CancellationTokenSource? _stopping;

    /// <summary>The board shown, or null before any save has been stored.</summary>
    public SectorBoard? Board { get; private set; }

    /// <summary>The game shown. Alerts, chat and rules follow it.</summary>
    public long? GameId { get; private set; }

    /// <summary>The game that saved most recently: the one being played.</summary>
    public long? LiveGameId { get; private set; }

    /// <summary>The live game's newest save, which may be a different game from the one shown.</summary>
    public string? LiveSaveDate { get; private set; }

    /// <summary>The player picked a game other than the live one: new saves of the live game don't switch the board.</summary>
    public bool IsPinned { get; private set; }

    /// <summary>The newest stored save of the game followed, which can be ahead of the board between rebuilds.</summary>
    public string? LatestSaveDate { get; private set; }

    /// <summary>When the latest save arrived (wall clock), for the status bar.</summary>
    public DateTimeOffset? LatestSaveAt { get; private set; }

    public bool IsBuilding { get; private set; }
    public string? Error { get; private set; }

    /// <summary>True when the latest save is newer than the live board (inside the rebuild interval).</summary>
    public bool IsBehind => Board is { IsHistorical: false } board && LatestSaveDate is not null && board.GameDate != LatestSaveDate;

    /// <summary>Raised whenever anything above changes. May fire on any thread.</summary>
    public event Action? Changed;

    /// <summary>
    /// A save brought a game onto the board: the first save of a game this session, or a save from a
    /// different game than the one shown. The layout uses it to leave the Games page for the board.
    /// May fire on any thread.
    /// </summary>
    public event Action<long>? LiveGameOpened;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _stopping = new CancellationTokenSource();
        events.SaveIngested += OnSaveIngested;

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        events.SaveIngested -= OnSaveIngested;
        _stopping?.Cancel();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Shows another recorded game (its latest stored state). Picking a game other than the live one
    /// pins it, so the live game's saves don't switch the board back; picking the live one follows it again.
    /// </summary>
    public async Task SelectGameAsync(long gameId)
    {
        if (gameId == GameId)
        {
            return;
        }

        GameId = gameId;
        IsPinned = LiveGameId is { } live && gameId != live;
        Board = null;
        LatestSaveDate = IsPinned ? null : LiveSaveDate;
        LatestSaveAt = null;
        Notify();

        await BuildAsync(null, _stopping?.Token ?? CancellationToken.None);
        LatestSaveDate ??= Board?.GameDate;
        Notify();
    }

    /// <summary>Back to the game being played.</summary>
    public Task FollowLiveAsync() => LiveGameId is { } live ? SelectGameAsync(live) : Task.CompletedTask;

    /// <summary>Rebuilds the live board now, whatever the interval says.</summary>
    public Task RebuildAsync() => BuildAsync(null, _stopping?.Token ?? CancellationToken.None);

    /// <summary>Shows the state at <paramref name="gameDate"/> (a timeline year's last save).</summary>
    public Task ShowDateAsync(string gameDate) => BuildAsync(gameDate, _stopping?.Token ?? CancellationToken.None);

    /// <summary>Back to the latest save.</summary>
    public Task ShowLiveAsync() => RebuildAsync();

    /// <summary>
    /// A game was deleted: stop showing or following it. The board goes blank (as at startup) until
    /// another game is picked or a save arrives; alerts and chat follow and clear.
    /// </summary>
    public void ForgetGame(long gameId)
    {
        if (LiveGameId == gameId)
        {
            LiveGameId = null;
            LiveSaveDate = null;
        }

        if (GameId == gameId)
        {
            GameId = null;
            Board = null;
            IsPinned = false;
            LatestSaveDate = null;
            LatestSaveAt = null;
            Error = null;
        }

        Notify();
    }

    private void OnSaveIngested(SaveIngestResult result)
    {
        if (result.GameId is not { } gameId || result.Outcome is not (SaveIngestOutcome.Stored or SaveIngestOutcome.Duplicate))
        {
            return;
        }

        var newlyLive = LiveGameId != gameId;
        LiveGameId = gameId;
        LiveSaveDate = result.GameDate;

        // Looking at another game: keep showing it, and let the page offer the way back.
        if (IsPinned && GameId != gameId)
        {
            Notify();
            return;
        }

        var switched = GameId != gameId;
        GameId = gameId;
        IsPinned = false;
        LatestSaveDate = result.GameDate;
        LatestSaveAt = DateTimeOffset.Now;

        var due = switched
            || Board is null
            || (!Board.IsHistorical && MonthsBetween(Board.GameDate, result.GameDate) >= Math.Max(1, options.CurrentValue.RebuildEveryMonths));

        if (due)
        {
            _ = BuildAsync(null, _stopping?.Token ?? CancellationToken.None);
        }
        else
        {
            Notify();
        }

        if (switched || newlyLive)
        {
            LiveGameOpened?.Invoke(gameId);
        }
    }

    private async Task BuildAsync(string? atDate, CancellationToken cancellationToken)
    {
        if (GameId is not { } gameId)
        {
            return;
        }

        await _build.WaitAsync(cancellationToken);
        try
        {
            IsBuilding = true;
            Notify();

            await using var scope = scopes.CreateAsyncScope();
            var board = await scope.ServiceProvider.GetRequiredService<IBoardService>().BuildAsync(gameId, atDate, cancellationToken);
            if (board is not null)
            {
                Board = board;
            }

            Error = null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Couldn't build the sector board for game {GameId}", gameId);
            Error = "Couldn't build the sector board. See the log for details.";
        }
        finally
        {
            IsBuilding = false;
            _build.Release();
            Notify();
        }
    }

    /// <summary>Whole in-game months from one date to a later one.</summary>
    internal static int MonthsBetween(string from, string to)
    {
        if (!GameDate.TryParse(from, out var a) || !GameDate.TryParse(to, out var b))
        {
            return int.MaxValue;
        }

        return (b.Year - a.Year) * 12 + (b.Month - a.Month) - (b.Day < a.Day ? 1 : 0);
    }

    private void Notify() => Changed?.Invoke();
}
