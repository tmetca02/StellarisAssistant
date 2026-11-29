using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.AI;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Database.Models;
using StellarisAssistant.Services;

namespace StellarisAssistant.App.Services;

/// <summary>What the Settings screen edits. <see cref="Password"/> is only a new password: empty keeps the saved one.</summary>
public sealed class SettingsModel
{
    public string SaveGamesFolder { get; set; } = string.Empty;
    public string StellarisFolder { get; set; } = string.Empty;
    public int RebuildEveryMonths { get; set; } = 12;
    public int BookmarkEveryYears { get; set; } = 10;

    public DatabaseProvider Provider { get; set; } = DatabaseProvider.PostgreSQL;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string DatabaseName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public SSLOptions SSLOption { get; set; } = SSLOptions.Prefer;

    public AiProvider AiProvider { get; set; } = AiProvider.None;
    public string AiPreset { get; set; } = AiPresets.Ollama.Name;
    public string AiEndpoint { get; set; } = string.Empty;
    public string AiModel { get; set; } = string.Empty;
    public int AiMaxOutputTokens { get; set; } = 2048;

    /// <summary>Chat tokens a month, 0 for no limit.</summary>
    public long AiMonthlyTokenBudget { get; set; }
    public string AiEmbeddingEndpoint { get; set; } = string.Empty;
    public string AiEmbeddingModel { get; set; } = string.Empty;

    /// <summary>A new chat API key; empty keeps the saved one for that server.</summary>
    public string AiApiKey { get; set; } = string.Empty;

    /// <summary>A new key for a separate embedding server; empty keeps the saved one.</summary>
    public string AiEmbeddingApiKey { get; set; } = string.Empty;
}

/// <param name="Test">The connection test, when the database settings changed.</param>
/// <param name="Init">Preparing the new database, when the database settings changed.</param>
public sealed record SettingsSaveResult(bool Saved, string Message, DatabaseConnectionTest? Test = null, DatabaseInitResult? Init = null);

/// <summary>
/// Loads, checks, tests and saves the settings the user can change. Saving a new database connection
/// tests it and prepares the database (creates it, applies the scripts) first: if either fails, nothing
/// is written and the app stays on the current database. Then the password goes to Windows Credential
/// Manager and the rest to the user settings file, whose reload switches the app over without a restart.
/// </summary>
public sealed class SettingsService(
    IOptionsMonitor<AssistantOptions> assistant,
    IOptionsMonitor<IngestionOptions> ingestion,
    IOptionsMonitor<DatabaseOptions> database,
    IOptionsMonitor<AiOptions> ai,
    AiConnectionTester aiTester,
    IDatabaseFacade facade,
    DatabaseInitializer initializer,
    CredentialStore credentials,
    IConfiguration configuration,
    ILogger<SettingsService> logger)
{
    /// <summary>
    /// Settings files that still hold a database password in plain text (e.g. "appsettings.json"). Save
    /// copies it to Credential Manager; the copy in appsettings.json has to be removed by hand, since
    /// that file ships with the app (and may be in source control).
    /// </summary>
    public IReadOnlyList<string> FilesWithPassword =>
        configuration is IConfigurationRoot root
            ? root.Providers
                .OfType<FileConfigurationProvider>()
                .Where(p => p.TryGet($"{DatabaseOptions.SectionName}:Password", out var value) && !string.IsNullOrEmpty(value))
                .Select(p => p.Source.Path ?? "a settings file")
                .ToList()
            : [];

    /// <summary>True when a password is saved for the current connection.</summary>
    public bool HasSavedPassword => database.CurrentValue.Password.Length > 0;

    public SettingsModel Load()
    {
        var db = database.CurrentValue;
        return new SettingsModel
        {
            SaveGamesFolder = assistant.CurrentValue.SaveGamesFolder,
            StellarisFolder = ingestion.CurrentValue.StellarisFolder,
            RebuildEveryMonths = assistant.CurrentValue.RebuildEveryMonths,
            BookmarkEveryYears = ingestion.CurrentValue.BookmarkEveryYears,
            Provider = db.Provider,
            Host = db.Host,
            Port = db.Port,
            DatabaseName = db.DatabaseName,
            Username = db.Username,
            SSLOption = db.SSLOption,
            AiProvider = ai.CurrentValue.Provider,
            AiPreset = ai.CurrentValue.Preset,
            AiEndpoint = ai.CurrentValue.Endpoint,
            AiModel = ai.CurrentValue.Model,
            AiMaxOutputTokens = ai.CurrentValue.MaxOutputTokens,
            AiMonthlyTokenBudget = ai.CurrentValue.MonthlyTokenBudget,
            AiEmbeddingEndpoint = ai.CurrentValue.EmbeddingEndpoint,
            AiEmbeddingModel = ai.CurrentValue.EmbeddingModel,
        };
    }

    /// <summary>Whether Credential Manager has a key for the chat server the model points at.</summary>
    public bool HasSavedAiKey(SettingsModel model) =>
        TryRead(CredentialStore.AiTarget(CredentialStore.AiChatEndpoint(model.AiProvider, model.AiEndpoint))) is { Length: > 0 };

    /// <summary>Whether the embedding server is a different server from chat, so it needs its own key.</summary>
    public static bool HasSeparateEmbeddingServer(SettingsModel model) =>
        ToAiOptionsWithoutKeys(model).ResolvedEmbeddingEndpoint is { } embeddings
        && CredentialStore.AiTarget(embeddings) != CredentialStore.AiTarget(CredentialStore.AiChatEndpoint(model.AiProvider, model.AiEndpoint));

    public bool HasSavedEmbeddingKey(SettingsModel model) =>
        ToAiOptionsWithoutKeys(model).ResolvedEmbeddingEndpoint is { } embeddings && TryRead(CredentialStore.AiTarget(embeddings)) is { Length: > 0 };

    /// <summary>Runs the AI connection test on the settings as entered (new keys included), without saving them.</summary>
    public Task<AiConnectionTest> TestAiAsync(SettingsModel model, CancellationToken cancellationToken = default) =>
        aiTester.TestAsync(ToAiOptions(model), cancellationToken);

    /// <summary>Problems that stop a save, one line each. Empty when the settings can be saved.</summary>
    public IReadOnlyList<string> Validate(SettingsModel model)
    {
        var problems = new List<string>();
        if (model.SaveGamesFolder.Length > 0 && !Directory.Exists(model.SaveGamesFolder))
        {
            problems.Add("The save games folder doesn't exist.");
        }

        if (model.StellarisFolder.Length > 0 && !Directory.Exists(Path.Combine(model.StellarisFolder, "localisation")))
        {
            problems.Add("The Stellaris folder should be the game's install folder (the one holding localisation and common).");
        }

        if (model.RebuildEveryMonths is < 1 or > 120)
        {
            problems.Add("Rebuild the board every 1 to 120 in-game months.");
        }

        if (model.BookmarkEveryYears is < 1 or > 100)
        {
            problems.Add("Bookmark every 1 to 100 in-game years.");
        }

        if (string.IsNullOrWhiteSpace(model.Host))
        {
            problems.Add("Enter the database server.");
        }

        if (model.Port is < 0 or > 65535)
        {
            problems.Add("The port is 0 (the default) or 1 to 65535.");
        }

        if (string.IsNullOrWhiteSpace(model.DatabaseName))
        {
            problems.Add("Enter the database name.");
        }

        if (model.Provider == DatabaseProvider.PostgreSQL && string.IsNullOrWhiteSpace(model.Username))
        {
            problems.Add("Enter the PostgreSQL username.");
        }

        if (model.AiProvider != AiProvider.None)
        {
            if (ChatClientFactory.Incomplete(ToAiOptions(model)) is { } aiProblem)
            {
                problems.Add("AI: " + aiProblem);
            }

            if (model.AiMaxOutputTokens is < 16 or > 64000)
            {
                problems.Add("AI: the reply limit is 16 to 64,000 tokens.");
            }

            if (model.AiMonthlyTokenBudget < 0)
            {
                problems.Add("AI: the monthly token budget can't be negative (0 means no limit).");
            }

            if (model.AiEmbeddingEndpoint.Trim().Length > 0 && !Uri.TryCreate(model.AiEmbeddingEndpoint.Trim(), UriKind.Absolute, out _))
            {
                problems.Add("AI: the embedding server should be an address such as http://localhost:11434/v1.");
            }

            if (model.AiEmbeddingModel.Trim().Length > 0 && ToAiOptionsWithoutKeys(model).ResolvedEmbeddingEndpoint is null)
            {
                problems.Add("AI: Anthropic has no embeddings; enter an OpenAI-compatible embedding server, or clear the embedding model.");
            }
        }

        return problems;
    }

    /// <summary>The connection string the settings build, password masked.</summary>
    public string DescribeConnection(SettingsModel model)
    {
        try
        {
            return ToDatabaseOptions(model).DescribeConnection();
        }
        catch (Exception ex)
        {
            return $"(can't build a connection string: {ex.Message})";
        }
    }

    public Task<DatabaseConnectionTest> TestConnectionAsync(SettingsModel model, CancellationToken cancellationToken = default) =>
        facade.TestConnectionAsync(ToDatabaseOptions(model), cancellationToken);

    public async Task<SettingsSaveResult> SaveAsync(SettingsModel model, CancellationToken cancellationToken = default)
    {
        var problems = Validate(model);
        if (problems.Count > 0)
        {
            return new SettingsSaveResult(false, "Not saved: " + string.Join(" ", problems));
        }

        var candidate = ToDatabaseOptions(model);
        var connectionChanged = !candidate.HasSameConnection(database.CurrentValue);

        DatabaseConnectionTest? test = null;
        DatabaseInitResult? init = null;
        if (connectionChanged)
        {
            test = await facade.TestConnectionAsync(candidate, cancellationToken);
            if (!test.Succeeded)
            {
                return new SettingsSaveResult(false, "Not saved: the new database connection failed. Nothing was changed.", test);
            }

            init = await initializer.InitializeAsync(candidate, cancellationToken);
            if (!init.Succeeded)
            {
                return new SettingsSaveResult(false, "Not saved: the new database couldn't be prepared. Nothing was changed.", test, init);
            }
        }

        try
        {
            // The password lives in Credential Manager; any copy left in the settings file is removed below.
            var target = CredentialStore.DatabaseTarget(candidate);
            if (candidate.Password.Length > 0 && credentials.Read(target) != candidate.Password)
            {
                credentials.Write(target, candidate.Username, candidate.Password);
            }

            // AI keys go to Credential Manager per server; the settings file only says which server.
            var aiOptions = ToAiOptionsWithoutKeys(model);
            if (model.AiApiKey.Length > 0)
            {
                credentials.Write(CredentialStore.AiTarget(CredentialStore.AiChatEndpoint(aiOptions.Provider, aiOptions.Endpoint)), "api-key", model.AiApiKey);
            }

            if (model.AiEmbeddingApiKey.Length > 0 && aiOptions.ResolvedEmbeddingEndpoint is { } embeddingServer)
            {
                credentials.Write(CredentialStore.AiTarget(embeddingServer), "api-key", model.AiEmbeddingApiKey);
            }

            await UserSettingsFile.UpdateAsync(root =>
            {
                var db = UserSettingsFile.Section(root, DatabaseOptions.SectionName);
                db["Provider"] = candidate.Provider.ToString();
                db["Host"] = candidate.Host;
                db["Port"] = candidate.Port;
                db["DatabaseName"] = candidate.DatabaseName;
                db["Username"] = candidate.Username;
                db["SSLOption"] = candidate.SSLOption.ToString();
                db.Remove("Password");

                var app = UserSettingsFile.Section(root, AssistantOptions.SectionName);
                app["SaveGamesFolder"] = model.SaveGamesFolder;
                app["StellarisFolder"] = model.StellarisFolder;
                app["RebuildEveryMonths"] = model.RebuildEveryMonths;
                app["BookmarkEveryYears"] = model.BookmarkEveryYears;

                var aiSection = UserSettingsFile.Section(root, AiOptions.SectionName);
                aiSection["Provider"] = aiOptions.Provider.ToString();
                aiSection["Preset"] = aiOptions.Preset;
                aiSection["Endpoint"] = aiOptions.Endpoint;
                aiSection["Model"] = aiOptions.Model;
                aiSection["MaxOutputTokens"] = aiOptions.MaxOutputTokens;
                aiSection["MonthlyTokenBudget"] = aiOptions.MonthlyTokenBudget;
                aiSection["EmbeddingEndpoint"] = aiOptions.EmbeddingEndpoint;
                aiSection["EmbeddingModel"] = aiOptions.EmbeddingModel;
                aiSection.Remove("ApiKey");
                aiSection.Remove("EmbeddingApiKey");
            }, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Saving settings failed");
            return new SettingsSaveResult(false, $"Not saved: {ex.Message}", test, init);
        }

        var message = connectionChanged
            ? $"Saved. Switched to {candidate.DatabaseName} on {candidate.Host}."
            : "Saved.";
        return new SettingsSaveResult(true, message, test, init);
    }

    /// <summary>
    /// The database settings the model describes. A blank password means "keep the saved one": the
    /// current password if it's the same login, else whatever Credential Manager holds for the new one.
    /// </summary>
    private DatabaseOptions ToDatabaseOptions(SettingsModel model)
    {
        var current = database.CurrentValue;
        var options = current.Clone();
        options.Provider = model.Provider;
        options.Host = model.Host.Trim();
        options.Port = model.Port;
        options.DatabaseName = model.DatabaseName.Trim();
        options.Username = model.Username.Trim();
        options.SSLOption = model.SSLOption;

        if (model.Password.Length > 0)
        {
            options.Password = model.Password;
        }
        else if (CredentialStore.DatabaseTarget(options) != CredentialStore.DatabaseTarget(current))
        {
            options.Password = TryRead(CredentialStore.DatabaseTarget(options)) ?? string.Empty;
        }

        return options;
    }

    /// <summary>The AI settings the model describes, with no keys.</summary>
    private static AiOptions ToAiOptionsWithoutKeys(SettingsModel model) => new()
    {
        Provider = model.AiProvider,
        Preset = model.AiPreset,
        Endpoint = model.AiProvider == AiProvider.OpenAICompatible ? model.AiEndpoint.Trim() : string.Empty,
        Model = model.AiModel.Trim(),
        MaxOutputTokens = model.AiMaxOutputTokens,
        MonthlyTokenBudget = model.AiMonthlyTokenBudget,
        EmbeddingEndpoint = model.AiEmbeddingEndpoint.Trim(),
        EmbeddingModel = model.AiEmbeddingModel.Trim(),
    };

    /// <summary>
    /// The AI settings the model describes, keys included: a key typed in the form, else the one saved
    /// for that server, so a test runs on exactly what would be saved.
    /// </summary>
    private AiOptions ToAiOptions(SettingsModel model)
    {
        var options = ToAiOptionsWithoutKeys(model);
        options.ApiKey = model.AiApiKey.Length > 0
            ? model.AiApiKey
            : TryRead(CredentialStore.AiTarget(CredentialStore.AiChatEndpoint(options.Provider, options.Endpoint))) ?? string.Empty;

        if (options.ResolvedEmbeddingEndpoint is { } embeddings)
        {
            var sameServer = CredentialStore.AiTarget(embeddings) == CredentialStore.AiTarget(CredentialStore.AiChatEndpoint(options.Provider, options.Endpoint));
            options.EmbeddingApiKey = model.AiEmbeddingApiKey.Length > 0 ? model.AiEmbeddingApiKey
                : sameServer ? options.ApiKey
                : TryRead(CredentialStore.AiTarget(embeddings)) ?? string.Empty;
        }

        return options;
    }

    private string? TryRead(string target)
    {
        try
        {
            return credentials.Read(target);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Couldn't read Windows Credential Manager");
            return null;
        }
    }
}
