using System.Data.Common;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Database.Providers;

namespace StellarisAssistant.Database.Facades;

/// <summary>Binds each command to the transaction's connection. The facade owns both lifetimes.</summary>
internal sealed class DatabaseTransaction(DbConnection connection, DbTransaction transaction, IDatabaseProvider provider) : IDatabaseTransaction
{
  public Task<DbDataReader> ExecuteReaderAsync(DbCommand command, CancellationToken cancellationToken = default) =>
    Bind(command).ExecuteReaderAsync(cancellationToken);

  public Task<int> ExecuteNonQueryAsync(DbCommand command, CancellationToken cancellationToken = default) =>
    Bind(command).ExecuteNonQueryAsync(cancellationToken);

  public Task<object?> ExecuteScalarAsync(DbCommand command, CancellationToken cancellationToken = default) =>
    Bind(command).ExecuteScalarAsync(cancellationToken);

  private DbCommand Bind(DbCommand command)
  {
    if (!provider.Owns(command))
    {
      throw new InvalidOperationException(
        $"This command was created for a different database provider than this transaction's ({provider.Kind}). " +
        "The database settings changed while the transaction was being built; create the command again.");
    }

    provider.PrepareCommand(command);
    command.Connection = connection;
    command.Transaction = transaction;
    return command;
  }
}
