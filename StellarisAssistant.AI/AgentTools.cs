using Microsoft.Extensions.AI;
using StellarisAssistant.Services.Agent;

namespace StellarisAssistant.AI;

/// <summary>
/// The game and memory tools as the model sees them. Names are snake_case (what most models are trained
/// on); descriptions come from the [Description] attributes on <see cref="GameTools"/>, and the
/// CancellationToken parameters are filled in by the pipeline, not by the model.
/// </summary>
public static class AgentTools
{
  public static IList<AITool> For(GameTools tools) =>
  [
    AIFunctionFactory.Create((Func<CancellationToken, Task<EmpireOverview>>)tools.GetEmpireOverviewAsync, "get_empire_overview"),
    AIFunctionFactory.Create((Func<string?, CancellationToken, Task<IReadOnlyList<PlanetSummary>>>)tools.GetPlanetsAsync, "get_planets"),
    AIFunctionFactory.Create((Func<CancellationToken, Task<DiplomacySummary>>)tools.GetDiplomacyAsync, "get_diplomacy"),
    AIFunctionFactory.Create((Func<string, int?, int?, CancellationToken, Task<MetricHistory>>)tools.GetMetricHistoryAsync, "get_metric_history"),
    AIFunctionFactory.Create((Func<bool, CancellationToken, Task<IReadOnlyList<AlertSummary>>>)tools.GetAlertsAsync, "get_alerts"),
    AIFunctionFactory.Create((Func<string, string?, int, CancellationToken, Task<IReadOnlyList<ReferenceSummary>>>)tools.SearchReferenceAsync, "search_reference"),
    AIFunctionFactory.Create((Func<string, string?, int, CancellationToken, Task<IReadOnlyList<GuideSummary>>>)tools.SearchGuidesAsync, "search_guides"),
    AIFunctionFactory.Create((Func<CancellationToken, Task<EvolutionSummary?>>)tools.GetAdaptiveEvolutionAsync, "get_adaptive_evolution"),
    AIFunctionFactory.Create((Func<string, CancellationToken, Task<EventStory?>>)tools.GetEventStoryAsync, "get_event_story"),
    AIFunctionFactory.Create((Func<CancellationToken, Task<EventProgress>>)tools.GetEventProgressAsync, "get_event_progress"),
    AIFunctionFactory.Create((Func<string?, int?, CancellationToken, Task<ResearchStatus>>)tools.GetResearchAsync, "get_research"),
    AIFunctionFactory.Create((Func<string, int, CancellationToken, Task<IReadOnlyList<PastChatPassage>>>)tools.SearchPastChatsAsync, "search_past_chats"),
    AIFunctionFactory.Create((Func<string, string, CancellationToken, Task<MemoryNote>>)tools.RememberAsync, "remember"),
    AIFunctionFactory.Create((Func<long, string, CancellationToken, Task<MemoryNote>>)tools.UpdateMemoryAsync, "update_memory"),
    AIFunctionFactory.Create((Func<long, CancellationToken, Task<string>>)tools.ForgetMemoryAsync, "forget_memory"),
    AIFunctionFactory.Create((Func<string?, CancellationToken, Task<IReadOnlyList<MemoryNote>>>)tools.RecallMemoriesAsync, "recall_memories"),
    AIFunctionFactory.Create(
      (Func<string, string, string, string, double, double?, bool, string, string?, string, string, string?, string?, double?, string?, CancellationToken, Task<ProposedRule>>)tools.ProposeAlertRuleAsync,
      "propose_alert_rule"),
    AIFunctionFactory.Create((Func<CancellationToken, Task<IReadOnlyList<ProposedRule>>>)tools.ListAlertRulesAsync, "list_alert_rules"),
  ];
}
