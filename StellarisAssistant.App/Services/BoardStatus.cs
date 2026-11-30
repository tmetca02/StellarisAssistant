namespace StellarisAssistant.App.Services;

/// <summary>The board's freshness line, the same on the desktop and the tablet.</summary>
public static class BoardStatus
{
    public static string? Note(BoardState board, AssistantOptions options)
    {
        var months = Math.Max(1, options.RebuildEveryMonths);
        if (board.Board is { IsHistorical: true })
        {
            return board.LatestSaveDate is { } latest ? $"latest save {latest}" : null;
        }

        return board.IsBehind
            ? $"latest save {board.LatestSaveDate} · rebuilds every {months} months"
            : $"rebuilds every {months} months";
    }
}
