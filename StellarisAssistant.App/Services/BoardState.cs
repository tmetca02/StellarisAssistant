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
/// The board the app is showing, shared by every view (and later the tablet page). Follows the most
/// recently saved game. After each save it rebuilds, at most once every N in-game months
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

    public long? GameId { get; private set; }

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

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _stopping = new CancellationTokenSource();
        events.SaveIngested += OnSaveIngested;

        // Show the most recently active game straight away, without waiting for the next save.
        _ = Task.Run(async () =>
        {
            try
            {
                await database.WaitAsync(_stopping.Token);
                await using var scope = scopes.CreateAsyncScope();
                var latest = (await scope.ServiceProvider.GetRequiredService<IGameService>().GetGamesAsync(cancellationToken: _stopping.Token))
                    .FirstOrDefault();
                if (latest is not null && GameId is null)
                {
                    GameId = latest.GameId;
                    await BuildAsync(null, _stopping.Token);
                    LatestSaveDate = Board?.GameDate;
                    Notify();
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Couldn't load the last game's board at startup");
            }
        }, cancellationToken);

        await Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        events.SaveIngested -= OnSaveIngested;
        _stopping?.Cancel();
        return Task.CompletedTask;
    }

    /// <summary>Rebuilds the live board now, whatever the interval says.</summary>
    public Task RebuildAsync() => BuildAsync(null, _stopping?.Token ?? CancellationToken.None);

    /// <summary>Shows the state at <paramref name="gameDate"/> (a timeline year's last save).</summary>
    public Task ShowDateAsync(string gameDate) => BuildAsync(gameDate, _stopping?.Token ?? CancellationToken.None);

    /// <summary>Back to the latest save.</summary>
    public Task ShowLiveAsync() => RebuildAsync();

    private void OnSaveIngested(SaveIngestResult result)
    {
        if (result.GameId is not { } gameId || result.Outcome is not (SaveIngestOutcome.Stored or SaveIngestOutcome.Duplicate))
        {
            return;
        }

        var switched = GameId != gameId;
        GameId = gameId;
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
