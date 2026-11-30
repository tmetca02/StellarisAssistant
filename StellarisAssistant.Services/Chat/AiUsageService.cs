using System.Data;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;

namespace StellarisAssistant.Services.Chat;

internal sealed class AiUsageService(IDatabaseFacade database) : IAiUsageService
{
  public async Task RecordAsync(string source, string? model, long inputTokens, long outputTokens, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_record_ai_request", CommandType.StoredProcedure);
    command.AddParameter("p_source", source);
    command.AddParameter("p_model", model).DbType = DbType.String;
    command.AddParameter("p_input_tokens", inputTokens);
    command.AddParameter("p_output_tokens", outputTokens);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }
}
