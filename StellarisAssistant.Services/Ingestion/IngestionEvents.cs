namespace StellarisAssistant.Services.Ingestion;

/// <summary>
/// Raised after each save is ingested, whatever the outcome, so the board, alerts and the status bar
/// can react. Handlers run on the watcher's thread: hand UI work to the UI's own dispatcher.
/// </summary>
public sealed class IngestionEvents
{
  public event Action<SaveIngestResult>? SaveIngested;

  public void Publish(SaveIngestResult result) => SaveIngested?.Invoke(result);
}
