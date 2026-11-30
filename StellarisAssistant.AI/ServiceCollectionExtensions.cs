using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StellarisAssistant.AI;

public static class ServiceCollectionExtensions
{
  /// <param name="section">The "AI" configuration section (<see cref="AiOptions"/>).</param>
  public static IServiceCollection AddAssistantAI(this IServiceCollection services, IConfiguration section)
  {
    services.Configure<AiOptions>(section);
    services.AddSingleton<ChatClientFactory>();
    services.AddSingleton<AiConnectionTester>();
    services.AddSingleton<ReferenceEmbedder>();
    services.AddSingleton<AiCompletion>();
    return services;
  }
}
