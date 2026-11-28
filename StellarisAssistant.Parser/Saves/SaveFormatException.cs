namespace StellarisAssistant.Parser.Saves;

/// <summary>The file isn't a save this parser can read (binary format, damaged zip, missing gamestate).</summary>
public sealed class SaveFormatException(string message, Exception? innerException = null)
  : Exception(message, innerException);
