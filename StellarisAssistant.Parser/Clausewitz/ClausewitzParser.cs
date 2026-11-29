namespace StellarisAssistant.Parser.Clausewitz;

/// <summary>
/// Parses Clausewitz (Paradox script) text. A 4.x gamestate is tens of megabytes, so a save is first
/// indexed by top-level section (<see cref="IndexTopLevel"/>), and each section is parsed only when it's needed.
/// </summary>
public static class ClausewitzParser
{
  private static readonly string[] ColourSpaces = ["hsv", "rgb", "hsv360"];

  /// <summary>Parses a whole document (or a block's body) into a root block node.</summary>
  public static ClausewitzNode Parse(string text) => Parse(text, 0, text.Length);

  /// <summary>Parses <c>text[start..end]</c> without copying it.</summary>
  public static ClausewitzNode Parse(string text, int start, int end)
  {
    ArgumentNullException.ThrowIfNull(text);
    ArgumentOutOfRangeException.ThrowIfNegative(start);
    ArgumentOutOfRangeException.ThrowIfGreaterThan(end, text.Length);

    var reader = new BlockReader(new ClausewitzLexer(text, start, end));
    return new ClausewitzNode(string.Empty, string.Empty, isBlock: true, reader.ReadBlock());
  }

  /// <summary>
  /// For each top-level key, the spans of its values: a block's span includes its braces.
  /// Keys can repeat, so each maps to a list.
  /// </summary>
  public static Dictionary<string, List<TextSpan>> IndexTopLevel(string text)
  {
    ArgumentNullException.ThrowIfNull(text);

    var index = new Dictionary<string, List<TextSpan>>(StringComparer.Ordinal);
    var lexer = new ClausewitzLexer(text, 0, text.Length);

    while (true)
    {
      var (kind, key) = lexer.Next();
      if (kind == TokenKind.EndOfFile)
      {
        break;
      }

      if (kind is not (TokenKind.Word or TokenKind.Quoted))
      {
        continue;
      }

      var afterKey = lexer.Position;
      if (lexer.Next().Kind != TokenKind.Operator)
      {
        lexer.Position = afterKey;
        continue;
      }

      lexer.SkipWhitespace();
      var valueStart = lexer.Position;
      TextSpan span;

      if (valueStart < text.Length && text[valueStart] == '{')
      {
        span = new TextSpan(valueStart, MatchBrace(text, valueStart));
        lexer.Position = span.End;
      }
      else
      {
        lexer.Next();
        span = new TextSpan(valueStart, lexer.Position);
      }

      if (!index.TryGetValue(key, out var spans))
      {
        index[key] = spans = [];
      }

      spans.Add(span);
    }

    return index;
  }

  /// <summary>The index just past the '}' that matches the '{' at <paramref name="openBrace"/>.</summary>
  internal static int MatchBrace(string text, int openBrace)
  {
    var depth = 0;
    var i = openBrace;
    var length = text.Length;

    while (i < length)
    {
      switch (text[i])
      {
        case '"':
          // Braces inside quoted strings don't count.
          i++;
          while (i < length && text[i] != '"')
          {
            if (text[i] == '\\')
            {
              i++;
            }

            i++;
          }

          break;

        case '#':
          while (i < length && text[i] != '\n')
          {
            i++;
          }

          continue;

        case '{':
          depth++;
          break;

        case '}':
          depth--;
          if (depth == 0)
          {
            return i + 1;
          }

          break;
      }

      i++;
    }

    return length;
  }

  /// <summary>Reads blocks with one token of lookahead.</summary>
  private sealed class BlockReader(ClausewitzLexer lexer)
  {
    private (TokenKind Kind, string Value) _peeked;
    private bool _hasPeeked;

    public List<ClausewitzNode> ReadBlock()
    {
      var nodes = new List<ClausewitzNode>();

      while (true)
      {
        var (kind, value) = Read();
        switch (kind)
        {
          case TokenKind.EndOfFile or TokenKind.Close:
            return nodes;

          case TokenKind.Open:
            nodes.Add(new ClausewitzNode(string.Empty, string.Empty, isBlock: true, ReadBlock()));
            continue;

          case TokenKind.Operator:
            continue; // stray operator
        }

        var next = Peek();
        if (next.Kind == TokenKind.Operator)
        {
          var (_, op) = Read();
          var (valueKind, valueText) = Read();

          if (valueKind == TokenKind.Open)
          {
            nodes.Add(new ClausewitzNode(value, string.Empty, isBlock: true, ReadBlock(), op));
            continue;
          }

          if (valueKind is TokenKind.EndOfFile or TokenKind.Close)
          {
            nodes.Add(new ClausewitzNode(value, string.Empty, isBlock: false, op: op));
            return nodes;
          }

          // key = rgb { ... } / hsv { ... }
          if (valueKind == TokenKind.Word && ColourSpaces.Contains(valueText) && Peek().Kind == TokenKind.Open)
          {
            Read();
            nodes.Add(new ClausewitzNode(value, valueText, isBlock: true, ReadBlock(), op));
            continue;
          }

          nodes.Add(new ClausewitzNode(value, valueText, isBlock: false, op: op));
          continue;
        }

        // A bare colour inside a list: rgb { ... }
        if (next.Kind == TokenKind.Open && kind == TokenKind.Word && value is "hsv" or "rgb")
        {
          Read();
          nodes.Add(new ClausewitzNode(string.Empty, value, isBlock: true, ReadBlock()));
          continue;
        }

        nodes.Add(new ClausewitzNode(string.Empty, value, isBlock: false));
      }
    }

    private (TokenKind Kind, string Value) Read()
    {
      if (_hasPeeked)
      {
        _hasPeeked = false;
        return _peeked;
      }

      return lexer.Next();
    }

    private (TokenKind Kind, string Value) Peek()
    {
      if (!_hasPeeked)
      {
        _peeked = lexer.Next();
        _hasPeeked = true;
      }

      return _peeked;
    }
  }
}
