using System.Data.Common;

namespace StellarisAssistant.Database.Extensions;

public static class DbCommandExtensions
{
  /// <summary>
  /// Adds a named parameter using the command's own provider, so callers never reference Npgsql or SqlClient.
  /// For a routine command, use the routine's own parameter name (<c>p_status</c>); a leading <c>@</c> is optional.
  /// Null becomes DBNull.
  /// </summary>
  public static DbParameter AddParameter(this DbCommand command, string name, object? value)
  {
    var parameter = command.CreateParameter();
    parameter.ParameterName = name;
    parameter.Value = value ?? DBNull.Value;
    command.Parameters.Add(parameter);
    return parameter;
  }
}
