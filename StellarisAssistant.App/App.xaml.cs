using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using StellarisAssistant.AI;
using StellarisAssistant.App.Services;
using StellarisAssistant.App.Tablet;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Services.Extensions;

namespace StellarisAssistant.App;

/// <summary>
/// Hosts the generic host (DI, configuration, logging, background services)
/// alongside the WPF application. The window is resolved from DI so the
/// BlazorWebView shares the same service provider.
/// </summary>
public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = e.Args,
            ContentRootPath = AppContext.BaseDirectory,
        });

        // User settings override appsettings.json. reloadOnChange lets a save from the Settings screen
        // (or a hand edit) reach IOptionsMonitor, which switches the database without a restart.
        // The folder must exist for the file watcher, even before the first save.
        Directory.CreateDirectory(Path.GetDirectoryName(AppInfo.UserSettingsPath)!);
        builder.Configuration.AddJsonFile(AppInfo.UserSettingsPath, optional: true, reloadOnChange: true);

        builder.Services.AddWpfBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        builder.Services.Configure<AssistantOptions>(builder.Configuration.GetSection(AssistantOptions.SectionName));
        builder.Services.AddDatabase(builder.Configuration.GetSection(DatabaseOptions.SectionName));
        builder.Services.AddAssistantServices(builder.Configuration.GetSection(AssistantOptions.SectionName));
        builder.Services.AddAssistantAI(builder.Configuration.GetSection(AiOptions.SectionName));
        builder.Services.AddSingleton<IPostConfigureOptions<AiOptions>, AiKeysFromCredentials>();

        // The database password comes from Windows Credential Manager, not a settings file.
        builder.Services.AddSingleton<CredentialStore>();
        builder.Services.AddSingleton<IPostConfigureOptions<DatabaseOptions>, DatabasePasswordFromCredentials>();
        builder.Services.AddSingleton<DatabaseInitializer>();

        // Settings screen.
        builder.Services.AddSingleton<FolderPicker>();
        builder.Services.AddScoped<SettingsService>();

        // Background services. The watcher waits for the first database initialization.
        builder.Services.AddSingleton<DatabaseReadiness>();
        builder.Services.AddHostedService<DatabaseStartupService>();
        builder.Services.AddHostedService<SaveWatcherService>();

        // The board is shared by every view, so it's a singleton that also runs as a hosted service.
        builder.Services.AddSingleton<BoardState>();
        builder.Services.AddHostedService(services => services.GetRequiredService<BoardState>());
        builder.Services.AddSingleton<LayoutPreferences>();
        builder.Services.AddSingleton<ChatState>();
        builder.Services.AddHostedService(services => services.GetRequiredService<ChatState>());
        builder.Services.AddSingleton<AdvisorDocsService>();
        builder.Services.AddHostedService(services => services.GetRequiredService<AdvisorDocsService>());
        builder.Services.AddSingleton<ReferenceEmbeddingService>();
        builder.Services.AddSingleton<StellarisAssistant.Services.Reference.IQueryEmbedder>(services => services.GetRequiredService<ReferenceEmbeddingService>());
        builder.Services.AddHostedService(services => services.GetRequiredService<ReferenceEmbeddingService>());
        builder.Services.AddSingleton<AlertState>();
        builder.Services.AddHostedService(services => services.GetRequiredService<AlertState>());

        // The tablet's LAN server: off unless turned on in Settings, restarted when its settings change.
        builder.Services.Configure<TabletOptions>(builder.Configuration.GetSection(TabletOptions.SectionName));
        builder.Services.AddSingleton<TabletPairing>();
        builder.Services.AddSingleton<TabletServer>();
        builder.Services.AddHostedService(services => services.GetRequiredService<TabletServer>());

        // Fully qualified: inside App, 'MainWindow' means the Application.MainWindow property.
        builder.Services.AddSingleton<global::StellarisAssistant.App.MainWindow>();

        _host = builder.Build();
        await _host.StartAsync();

        MainWindow = _host.Services.GetRequiredService<global::StellarisAssistant.App.MainWindow>();
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            // Run off the UI thread so hosted services can stop without dispatcher deadlocks.
            Task.Run(() => _host.StopAsync(TimeSpan.FromSeconds(5))).GetAwaiter().GetResult();
            _host.Dispose();
        }

        base.OnExit(e);
    }
}
