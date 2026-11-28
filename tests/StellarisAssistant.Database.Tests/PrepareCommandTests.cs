using System.Data;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Providers;

namespace StellarisAssistant.Database.Tests;

public class PrepareCommandTests
{
  private static readonly DatabaseOptions Options = new() { Host = "localhost", DatabaseName = "stellaris_assistant" };

  [Fact]
  public void Postgres_runs_a_table_function_with_select_and_named_arguments()
  {
    var provider = new PostgresProvider(Options);
    var command = provider.CreateCommand("fn_get_games", CommandType.TableDirect);
    command.AddParameter("p_status", null);

    provider.PrepareCommand(command);

    Assert.Equal("SELECT * FROM fn_get_games(p_status => @p_status)", command.CommandText);
    Assert.Equal(CommandType.Text, command.CommandType);
  }

  [Fact]
  public void Postgres_runs_a_procedure_with_call_and_passes_out_arguments_as_null()
  {
    var provider = new PostgresProvider(Options);
    var command = provider.CreateCommand("sp_upsert_game", CommandType.StoredProcedure);
    command.AddParameter("@p_save_folder", "save");
    command.AddParameter("p_game_id", null).Direction = ParameterDirection.Output;

    provider.PrepareCommand(command);

    Assert.Equal("CALL sp_upsert_game(p_save_folder => @p_save_folder, p_game_id => NULL)", command.CommandText);
  }

  [Fact]
  public void Postgres_prepare_is_safe_to_repeat_for_retries()
  {
    var provider = new PostgresProvider(Options);
    var command = provider.CreateCommand("fn_get_games", CommandType.TableDirect);

    provider.PrepareCommand(command);
    provider.PrepareCommand(command);

    Assert.Equal("SELECT * FROM fn_get_games()", command.CommandText);
  }

  [Fact]
  public void Postgres_rejects_anything_but_a_routine_name()
  {
    var provider = new PostgresProvider(Options);
    var command = provider.CreateCommand("fn_get_games(); DROP TABLE games; --", CommandType.TableDirect);

    Assert.Throws<ArgumentException>(() => provider.PrepareCommand(command));
  }

  [Fact]
  public void SqlServer_runs_both_routine_kinds_as_stored_procedures()
  {
    var provider = new SqlServerProvider(Options);
    var command = provider.CreateCommand("fn_get_games", CommandType.TableDirect);

    Assert.Equal("fn_get_games", command.CommandText);
    Assert.Equal(CommandType.StoredProcedure, command.CommandType);
  }
}
