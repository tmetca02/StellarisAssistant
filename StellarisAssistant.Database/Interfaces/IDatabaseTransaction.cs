using System.Data.Common;

namespace StellarisAssistant.Database.Interfaces;

/// <summary>
/// Runs commands on one connection inside one transaction. Handed to the work passed to
/// <see cref="IDatabaseFacade.ExecuteInTransactionAsync"/>; the facade commits or rolls back.
/// Dispose each reader before the next command: neither provider runs two commands at once on a connection
/// (SQL Server only can with MARS enabled).
/// </summary>
public interface IDatabaseTransaction
{
  Task<DbDataReader> ExecuteReaderAsync(DbCommand command, CancellationToken cancellationToken = default);
  Task<int> ExecuteNonQueryAsync(DbCommand command, CancellationToken cancellationToken = default);
  Task<object?> ExecuteScalarAsync(DbCommand command, CancellationToken cancellationToken = default);
}
