namespace StellarisAssistant.Parser.Clausewitz;

internal enum TokenKind : byte
{
  EndOfFile,
  Open,
  Close,
  Operator,
  Quoted,
  Word,
}

/// <summary>Splits Clausewitz text into tokens. Works on a range of a larger string, without copying it.</summary>
internal sealed class ClausewitzLexer(string text, int start, int end)
{
  private int _position = start;

  public int Position
  {
    get => _position;
    set => _position = value;
  }

  public string Text => text;

  public (TokenKind Kind, string Value) Next()
  {
    SkipWhitespaceAndComments();
    if (_position >= end)
    {
      return (TokenKind.EndOfFile, string.Empty);
    }

    var c = text[_position];
    switch (c)
    {
      case '{':
        _position++;
        return (TokenKind.Open, "{");

      case '}':
        _position++;
        return (TokenKind.Close, "}");

      // ?= ("equals, if the scope exists") is the one operator that starts with '?'.
      case '?' when _position + 1 < end && text[_position + 1] == '=':
      case '=' or '<' or '>' or '!':
      {
        var operatorStart = _position++;
        if (_position < end && text[_position] == '=')
        {
          _position++;
        }

        return (TokenKind.Operator, text[operatorStart.._position]);
      }

      case '"':
        return (TokenKind.Quoted, ReadQuoted());
    }

    var wordStart = _position;
    while (_position < end && !EndsWord(text[_position]))
    {
      _position++;
    }

    return (TokenKind.Word, text[wordStart.._position]);
  }

  public void SkipWhitespace()
  {
    while (_position < end && IsWhitespace(text[_position]))
    {
      _position++;
    }
  }

  private void SkipWhitespaceAndComments()
  {
    while (_position < end)
    {
      var c = text[_position];
      if (IsWhitespace(c))
      {
        _position++;
      }
      else if (c == '#')
      {
        while (_position < end && text[_position] != '\n')
        {
          _position++;
        }
      }
      else
      {
        return;
      }
    }
  }

  private string ReadQuoted()
  {
    _position++; // opening quote
    var valueStart = _position;
    var escaped = false;

    while (_position < end)
    {
      var c = text[_position];
      if (c == '\\')
      {
        escaped = true;
        _position += 2;
        continue;
      }

      if (c == '"')
      {
        break;
      }

      _position++;
    }

    var value = text[valueStart..Math.Min(_position, end)];
    _position++; // closing quote
    return escaped ? value.Replace("\\\"", "\"", StringComparison.Ordinal) : value;
  }

  private static bool IsWhitespace(char c) => c is ' ' or '\t' or '\n' or '\r';

  private static bool EndsWord(char c) =>
    c is ' ' or '\t' or '\n' or '\r' or '{' or '}' or '=' or '"' or '<' or '>' or '#';
}
