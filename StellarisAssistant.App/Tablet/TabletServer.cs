using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.App.Services;
using StellarisAssistant.Services.Tablet;
using StellarisAssistant.UI.Tablet;

namespace StellarisAssistant.App.Tablet;

public enum TabletServerState
{
    Off,
    Running,
    Failed,
}

/// <summary>
/// The tablet's web server: Kestrel inside the app, serving the shared board and alerts components
/// (Blazor Server, over SignalR) on the local network. Runs only while the Tablet setting is on, and
/// restarts when its settings change or the pairing token is renewed (which drops connected tablets).
/// Requests pass <see cref="TabletAccess"/>: local network only, the tablet's own paths only, and the
/// pairing cookie for everything but the pairing link.
/// </summary>
public sealed class TabletServer(
    IServiceProvider services,
    IOptionsMonitor<TabletOptions> options,
    TabletPairing pairing,
    ILoggerFactory loggerFactory) : IHostedService, IAsyncDisposable
{
    private readonly ILogger _logger = loggerFactory.CreateLogger<TabletServer>();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private WebApplication? _app;
    private LiveBoardFeed? _feed;
    private IDisposable? _subscription;

    public TabletServerState State { get; private set; }

    /// <summary>The port it's listening on while running.</summary>
    public int Port { get; private set; }

    /// <summary>Why it couldn't start (port in use...), when <see cref="State"/> is Failed.</summary>
    public string? Error { get; private set; }

    /// <summary>Raised (on any thread) when the server starts, stops or fails.</summary>
    public event Action? Changed;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _subscription = options.OnChange(changed => Task.Run(ApplyAsync));
        await ApplyAsync();
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _subscription?.Dispose();
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await StopServerAsync();
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>A new pairing token, and a restart so tablets connected with the old one are dropped.</summary>
    public async Task RenewPairingAsync()
    {
        pairing.Renew();
        await RestartAsync();
    }

    private Task ApplyAsync() => RestartAsync(onlyIfChanged: true);

    private async Task RestartAsync(bool onlyIfChanged = false)
    {
        await _gate.WaitAsync();
        try
        {
            var wanted = options.CurrentValue;
            var port = Math.Clamp(wanted.Port, 1024, 65535);
            if (onlyIfChanged && (wanted.Enabled ? State == TabletServerState.Running && Port == port : State == TabletServerState.Off))
            {
                return;
            }

            await StopServerAsync();
            if (wanted.Enabled)
            {
                await StartServerAsync(port);
            }
        }
        finally
        {
            _gate.Release();
            Changed?.Invoke();
        }
    }

    private async Task StartServerAsync(int port)
    {
        try
        {
            var token = pairing.Token;
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                // The app's own name, so the static assets manifest (StellarisAssistant.App.staticwebassets.endpoints.json) is found.
                ApplicationName = typeof(TabletServer).Assembly.GetName().Name,
                ContentRootPath = AppContext.BaseDirectory,
                WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot"),
                EnvironmentName = Environments.Production,
            });
            builder.Logging.ClearProviders();
            builder.Services.AddSingleton(loggerFactory);
            builder.WebHost.ConfigureKestrel(kestrel => kestrel.ListenAnyIP(port));

            // In a build (not a publish) the CSS and blazor.web.js live in the projects and NuGet folders,
            // found through the development manifest; this wires it up outside the Development environment too.
            builder.WebHost.UseStaticWebAssets();

            _feed = new LiveBoardFeed(
                services.GetRequiredService<BoardState>(),
                services.GetRequiredService<AlertState>(),
                services.GetRequiredService<IOptionsMonitor<AssistantOptions>>());
            builder.Services.AddSingleton<ILiveBoard>(_feed);
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

            var app = builder.Build();
            app.Use(async (context, next) =>
            {
                if (!TabletAccess.IsLocalNetwork(context.Connection.RemoteIpAddress))
                {
                    await Refuse(context, StatusCodes.Status403Forbidden, "This server only answers devices on the local network.");
                    return;
                }

                var path = context.Request.Path.Value;
                if (!TabletAccess.IsTabletPath(path))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                if (path != TabletAccess.PairPath && !TabletAccess.TokensMatch(context.Request.Cookies[TabletAccess.CookieName], pairing.Token))
                {
                    await Refuse(context, StatusCodes.Status401Unauthorized,
                        "This device isn't paired. In Stellaris Assistant on the PC, open Settings › Tablet and scan the code.");
                    return;
                }

                await next();
            });

            // blazor.web.js, copied next to the app at build (see the project file).
            var scripts = Path.Combine(AppContext.BaseDirectory, "tablet-assets");
            if (Directory.Exists(scripts))
            {
                app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(scripts) });
            }
            else
            {
                _logger.LogWarning("{Folder} is missing: the tablet page won't respond to taps", scripts);
            }

            app.MapGet(TabletAccess.PairPath, async (HttpContext context) =>
            {
                if (!TabletAccess.TokensMatch(context.Request.Query["code"], pairing.Token))
                {
                    await Refuse(context, StatusCodes.Status401Unauthorized,
                        "That pairing code isn't current. In Stellaris Assistant on the PC, open Settings › Tablet and scan the code again.");
                    return;
                }

                context.Response.Cookies.Append(TabletAccess.CookieName, pairing.Token, new CookieOptions
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.Lax, // sent when the camera app opens the link in the browser
                    MaxAge = TimeSpan.FromDays(400),
                    IsEssential = true,
                });
                context.Response.Redirect("/");
            });

            app.UseAntiforgery();
            app.MapStaticAssets();
            app.MapRazorComponents<TabletApp>().AddInteractiveServerRenderMode();

            await app.StartAsync();
            (_app, Port, State, Error) = (app, port, TabletServerState.Running, null);
            _logger.LogInformation("Tablet server listening on port {Port}", port);
        }
        catch (Exception ex)
        {
            await StopServerAsync();
            (State, Error) = (TabletServerState.Failed, ex is IOException or SocketException
                ? $"Port {port} is in use or blocked: pick another port. ({ex.Message})"
                : ex.Message);
            _logger.LogWarning(ex, "Tablet server didn't start on port {Port}", port);
        }
    }

    private async Task StopServerAsync()
    {
        if (_app is { } app)
        {
            _app = null;
            try
            {
                await app.StopAsync(TimeSpan.FromSeconds(3));
            }
            finally
            {
                await app.DisposeAsync();
            }
        }

        _feed?.Dispose();
        _feed = null;
        State = TabletServerState.Off;
        Error = null;
    }

    private static Task Refuse(HttpContext context, int status, string message)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "text/html; charset=utf-8";
        return context.Response.WriteAsync(
            "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">" +
            "<title>Stellaris Assistant</title></head>" +
            "<body style=\"background:#0A0F1C;color:#E6EAF2;font-family:system-ui,sans-serif;padding:15vh 24px;text-align:center\">" +
            $"<h1 style=\"font-size:22px\">Stellaris Assistant</h1><p>{WebUtility.HtmlEncode(message)}</p></body></html>");
    }

    /// <summary>
    /// The PC's addresses a tablet can reach: IPv4 on network adapters that are up and have a gateway
    /// (the home network), private ones first. Virtual adapters without a gateway (VPNs, Hyper-V) are left out.
    /// </summary>
    public static IReadOnlyList<string> LanAddresses()
    {
        try
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up
                    && n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
                .Select(n => n.GetIPProperties())
                .Where(p => p.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any)))
                .SelectMany(p => p.UnicastAddresses)
                .Select(u => u.Address)
                .Where(a => a.AddressFamily == AddressFamily.InterNetwork && TabletAccess.IsLocalNetwork(a) && !IPAddress.IsLoopback(a))
                .Select(a => a.ToString())
                .Distinct()
                .ToList();
        }
        catch (NetworkInformationException)
        {
            return [];
        }
    }

    public async ValueTask DisposeAsync()
    {
        _subscription?.Dispose();
        await StopServerAsync();
        _gate.Dispose();
    }
}
