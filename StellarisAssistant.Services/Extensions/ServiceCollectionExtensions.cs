using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Boards;
using StellarisAssistant.Services.Chat;
using StellarisAssistant.Services.Games;
using StellarisAssistant.Services.Ingestion;
using StellarisAssistant.Services.Reference;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.Services.Extensions;

public static class ServiceCollectionExtensions
{
  /// <summary>
  /// Registers the business services. Call after AddDatabase: they use the scoped IDatabaseFacade,
  /// so they're scoped too (a background service creates a scope per unit of work).
  /// </summary>
  /// <param name="section">The "Assistant" configuration section (<see cref="IngestionOptions"/>).</param>
  public static IServiceCollection AddAssistantServices(this IServiceCollection services, IConfiguration section)
  {
    services.Configure<IngestionOptions>(section);

    services.AddSingleton<IGameDataProvider, GameDataProvider>();
    services.AddSingleton<IngestionEvents>();
    services.AddScoped<IGameService, GameService>();
    services.AddScoped<ISnapshotService, SnapshotService>();
    services.AddScoped<ISaveIngester, SaveIngester>();
    services.AddScoped<IBoardService, BoardService>();
    services.AddScoped<IReferenceService, ReferenceService>();
    services.AddScoped<StellarisAssistant.Services.Evolution.IEvolutionService, StellarisAssistant.Services.Evolution.EvolutionService>();
    services.AddScoped<StellarisAssistant.Services.Guides.IGuideLibraryService, StellarisAssistant.Services.Guides.GuideLibraryService>();
    services.AddScoped<IAlertService, AlertService>();
    services.AddScoped<IAlertRuleService, AlertRuleService>();
    services.AddScoped<StellarisAssistant.Services.Plans.IPlanService, StellarisAssistant.Services.Plans.PlanService>();
    services.AddScoped<IChatHistoryService, ChatHistoryService>();
    services.AddScoped<IAiMemoryService, AiMemoryService>();
    services.AddScoped<IAiUsageService, AiUsageService>();
    return services;
  }
}
