namespace StellarisAssistant.Parser.Clausewitz;

/// <summary>A range of the source text: <see cref="Start"/> inclusive, <see cref="End"/> exclusive.</summary>
public readonly record struct TextSpan(int Start, int End)
{
  public int Length => End - Start;
}
