using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.AI;
using StellarisAssistant.Core;
using StellarisAssistant.Services.Agent;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Boards;
using StellarisAssistant.Services.Chat;
using StellarisAssistant.Services.Reference;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.App.Services;

/// <summary>
/// The chat for the game the board follows. Chats are saved (chat_conversations), so when the board
/// picks up a game (at startup or when another campaign saves) its most recent chat reopens with
/// its full context, and earlier ones can be picked from a list. Each question builds the chat client
/// from the current AI settings and the tools in a fresh scope, so a settings change applies from the
/// next question.
/// </summary>
public sealed class ChatState(
    IServiceScopeFactory scopes,
    IOptionsMonitor<AiOptions> options,
    ChatClientFactory factory,
    BoardState board,
    AlertState alerts,
    IQueryEmbedder embedder,
    ILogger<ChatState> logger) : IHostedService
{
    private const int TitleLength = 60;

    private readonly SemaphoreSlim _gate = new(1, 1);
    private long? _gameId;
    private long? _conversationId;
    private ChatSession? _session;
    private List<ChatEntry> _entries = [];
    private CancellationTokenSource? _running;

    public bool IsBusy { get; private set; }
    public bool IsLoading { get; private set; }

    /// <summary>The followed game's saved chats, most recent first.</summary>
    public IReadOnlyList<ChatConversation> Conversations { get; private set; } = [];

    /// <summary>The chat shown, or null for a new one (saved on its first question).</summary>
    public long? ConversationId => _conversationId;

    public IReadOnlyList<ChatEntry> Entries => _entries;

    /// <summary>Why chat can't run right now ("AI is off."), or null when it can.</summary>
    public string? Unavailable =>
        board.GameId is null ? "Pick a game, or save in Stellaris, to start a chat."
        : ChatClientFactory.Incomplete(options.CurrentValue);

    public string ProviderLabel => options.CurrentValue.Provider switch
    {
        AiProvider.Anthropic => $"Anthropic · {options.CurrentValue.Model}",
        AiProvider.OpenAICompatible => $"{options.CurrentValue.Preset} · {options.CurrentValue.Model}",
        _ => "AI off",
    };

    public long Tokens => Conversations.FirstOrDefault(c => c.ConversationId == _conversationId) is { } saved
        ? saved.InputTokens + saved.OutputTokens
        : (_session?.InputTokens ?? 0) + (_session?.OutputTokens ?? 0);

    /// <summary>Chat tokens used this calendar month, every game and model (null until first read).</summary>
    public long? MonthTokens { get; private set; }

    /// <summary>The monthly token budget, 0 for none.</summary>
    public long MonthlyBudget => Math.Max(0, options.CurrentValue.MonthlyTokenBudget);

    public bool BudgetReached => MonthlyBudget > 0 && MonthTokens >= MonthlyBudget;

    /// <summary>Within a fifth of the budget: the panel warns.</summary>
    public bool BudgetNearlyUsed => MonthlyBudget > 0 && MonthTokens >= MonthlyBudget * 0.8;

    /// <summary>The player's time zone as an IANA id (PostgreSQL's names), for calendar months.</summary>
    internal static string TimeZoneId() =>
        TimeZoneInfo.Local.HasIanaId ? TimeZoneInfo.Local.Id
        : TimeZoneInfo.TryConvertWindowsIdToIanaId(TimeZoneInfo.Local.Id, out var iana) ? iana
        : "UTC";

    /// <summary>Raised whenever the chat changes. May fire on any thread.</summary>
    public event Action? Changed;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        board.Changed += OnBoardChanged;
        OnBoardChanged();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        board.Changed -= OnBoardChanged;
        _running?.Cancel();
        return Task.CompletedTask;
    }

    /// <summary>Shows a saved chat and continues it with its stored context.</summary>
    public Task OpenAsync(long conversationId) => RunExclusiveAsync(() => LoadConversationAsync(conversationId));

    /// <summary>Starts a new chat; it's saved when the first question is asked.</summary>
    public void NewChat()
    {
        if (IsBusy)
        {
            return;
        }

        _conversationId = null;
        _session = null;
        _entries = [];
        Changed?.Invoke();
    }

    public Task DeleteAsync(long conversationId) => RunExclusiveAsync(async () =>
    {
        await using var scope = scopes.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IChatHistoryService>().DeleteAsync(conversationId);
        if (_conversationId == conversationId)
        {
            _conversationId = null;
            _session = null;
            _entries = [];
        }

        await RefreshListAsync(scope.ServiceProvider);
    });

    public async Task SendAsync(string text)
    {
        text = text.Trim();
        if (text.Length == 0 || IsBusy || board.GameId is not { } gameId || gameId != _gameId || Unavailable is not null)
        {
            return;
        }

        await _gate.WaitAsync();
        var date = board.LatestSaveDate ?? board.Board?.GameDate;

        // The budget is checked against the database, not the panel's last reading: other chats count too.
        await using (var check = scopes.CreateAsyncScope())
        {
            await RefreshUsageAsync(check.ServiceProvider);
        }

        if (BudgetReached)
        {
            _entries.Add(new ChatEntry(ChatEntryKind.Notice,
                $"This month's token budget is used up ({MonthTokens:N0} of {MonthlyBudget:N0}). Chat resumes next month, or raise the budget in Settings.", [], GameDate: date));
            _gate.Release();
            Changed?.Invoke();
            return;
        }

        IsBusy = true;
        _running = new CancellationTokenSource();
        var question = new ChatEntry(ChatEntryKind.User, text, [], GameDate: date);
        _entries.Add(question);
        Changed?.Invoke();

        var turnEntries = new List<ChatEntry> { question };
        IReadOnlyList<StoredChatMessage> turnMessages = [];
        long inputTokens = 0, outputTokens = 0;

        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var history = services.GetRequiredService<IChatHistoryService>();

            _conversationId ??= await history.CreateAsync(gameId, Shorten(text), date);
            _session ??= await NewSessionAsync(services, gameId);

            using var client = factory.CreateChatClient(options.CurrentValue)
                ?? throw new InvalidOperationException(ChatClientFactory.Incomplete(options.CurrentValue) ?? "AI isn't set up.");

            var tools = new GameTools(
                gameId,
                services.GetRequiredService<IBoardService>(),
                services.GetRequiredService<ISnapshotService>(),
                services.GetRequiredService<IAlertService>(),
                services.GetRequiredService<IReferenceService>(),
                history,
                services.GetRequiredService<IAiMemoryService>(),
                services.GetRequiredService<IAlertRuleService>())
            {
                ConversationId = _conversationId,
                GameDate = date,
                Embedder = embedder,
                Guides = services.GetRequiredService<StellarisAssistant.Services.Guides.IGuideLibraryService>(),
            };

            try
            {
                var turn = await _session.SendAsync(client, text, AgentTools.For(tools), _running.Token);
                if (turn.ToolsFailed)
                {
                    turnEntries.Add(new ChatEntry(ChatEntryKind.Notice, "This model rejected the game tools, so it answered without your save data, and the rest of this chat stays chat-only. Pick a model with tool calling for answers about your game; a new chat tries the tools again.", [], GameDate: date));
                }

                turnEntries.Add(new ChatEntry(ChatEntryKind.Assistant, turn.Text.Length > 0 ? turn.Text : "(no reply)", turn.ToolCalls, turn.InputTokens, turn.OutputTokens, date,
                    turn.ModelId is { Length: > 0 } modelId ? modelId : options.CurrentValue.Model.Trim()));
                turnMessages = turn.NewMessages;
                if (turn.ToolCalls.Any(c => c.Name == "propose_alert_rule" && !c.Failed))
                {
                    _ = alerts.ReloadAsync(); // the proposal shows up in the Rules list for approval
                }
                inputTokens = turn.InputTokens ?? 0;
                outputTokens = turn.OutputTokens ?? 0;
            }
            catch (OperationCanceledException)
            {
                turnEntries.Add(new ChatEntry(ChatEntryKind.Notice, "Stopped.", [], GameDate: date));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Chat request failed");
                turnEntries.Add(new ChatEntry(ChatEntryKind.Error, $"The AI request failed: {ex.Message}", [], GameDate: date));
            }

            _entries.AddRange(turnEntries.Skip(1));
            Changed?.Invoke();

            try
            {
                await history.AppendTurnAsync(_conversationId.Value, turnEntries, turnMessages, inputTokens, outputTokens);
                await RefreshListAsync(services);
                await RefreshUsageAsync(services);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Couldn't save the chat turn");
                _entries.Add(new ChatEntry(ChatEntryKind.Notice, "This turn couldn't be saved to the database; it stays here until the app closes.", [], GameDate: date));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Couldn't start the chat");
            _entries.Add(new ChatEntry(ChatEntryKind.Error, $"Couldn't start the chat: {ex.Message}", [], GameDate: date));
        }
        finally
        {
            IsBusy = false;
            _running.Dispose();
            _running = null;
            _gate.Release();
            Changed?.Invoke();
        }
    }

    public void Stop() => _running?.Cancel();

    // ---------------------------------------------------------------- Loading

    private void OnBoardChanged()
    {
        if (board.GameId is { } gameId && gameId != _gameId)
        {
            _ = RunExclusiveAsync(() => LoadGameAsync(gameId));
        }
        else if (board.GameId is null && _gameId is not null)
        {
            // The game was deleted: drop its chats. A question still running for it is stopped first.
            Stop();
            _ = RunExclusiveAsync(ClearGameAsync);
        }
    }

    private Task ClearGameAsync()
    {
        _gameId = null;
        _conversationId = null;
        _session = null;
        _entries = [];
        Conversations = [];
        return Task.CompletedTask;
    }

    /// <summary>The game's saved chats, and its most recent one opened.</summary>
    private async Task LoadGameAsync(long gameId)
    {
        _gameId = gameId;
        _conversationId = null;
        _session = null;
        _entries = [];

        await using var scope = scopes.CreateAsyncScope();
        await RefreshListAsync(scope.ServiceProvider);
        await RefreshUsageAsync(scope.ServiceProvider);
        if (Conversations.FirstOrDefault() is { } latest)
        {
            await LoadConversationAsync(latest.ConversationId);
        }
    }

    private async Task LoadConversationAsync(long conversationId)
    {
        if (_gameId is not { } gameId)
        {
            return;
        }

        await using var scope = scopes.CreateAsyncScope();
        var history = scope.ServiceProvider.GetRequiredService<IChatHistoryService>();
        var entries = await history.GetEntriesAsync(conversationId);
        var stored = await history.GetMessagesAsync(conversationId);

        _conversationId = conversationId;
        _entries = entries.ToList();
        _session = await NewSessionAsync(scope.ServiceProvider, gameId, stored);
    }

    /// <summary>A session briefed on the current save and the AI's memories.</summary>
    private async Task<ChatSession> NewSessionAsync(IServiceProvider services, long gameId, IReadOnlyList<StoredChatMessage>? stored = null)
    {
        var memories = await services.GetRequiredService<IAiMemoryService>().GetAsync(gameId, limit: 100);
        var prompt = ChatSession.SystemPromptFor(
            board.Board?.EmpireName ?? "their empire",
            board.LatestSaveDate ?? board.Board?.GameDate ?? "unknown",
            memories,
            board.Board?.Government?.ToString());
        return new ChatSession(prompt, stored);
    }

    private async Task RefreshListAsync(IServiceProvider services)
    {
        if (_gameId is { } gameId)
        {
            Conversations = await services.GetRequiredService<IChatHistoryService>().GetConversationsAsync(gameId);
        }
    }

    /// <summary>This month's total, read again; a failure keeps the last reading (chat isn't blocked by it).</summary>
    private async Task RefreshUsageAsync(IServiceProvider services)
    {
        try
        {
            var usage = await services.GetRequiredService<IChatHistoryService>().GetTokenUsageAsync(1, TimeZoneId());
            MonthTokens = usage.FirstOrDefault(u => u.IsTotal)?.Tokens ?? 0;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Couldn't read this month's token usage");
        }
    }

    private async Task RunExclusiveAsync(Func<Task> work)
    {
        await _gate.WaitAsync();
        IsLoading = true;
        Changed?.Invoke();
        try
        {
            await work();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Couldn't load the saved chats");
            _entries = [.. _entries, new ChatEntry(ChatEntryKind.Error, $"Couldn't load the saved chats: {ex.Message}", [])];
        }
        finally
        {
            IsLoading = false;
            _gate.Release();
            Changed?.Invoke();
        }
    }

    private static string Shorten(string text)
    {
        var line = text.ReplaceLineEndings(" ").Trim();
        return line.Length <= TitleLength ? line : line[..(TitleLength - 1)].TrimEnd() + "…";
    }
}
