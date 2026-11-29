namespace StellarisAssistant.Core;

/// <summary>
/// What a reference item is. Mirrors the PostgreSQL enum <c>ref_kind</c>
/// (StellarisAssistant.Data/Types/0004_ref_kind.sql). Keep both in the same order.
/// </summary>
public enum RefKind
{
  SpeciesTrait,
  Civic,
  Origin,
  Ethic,
  Authority,
  Technology,
}
