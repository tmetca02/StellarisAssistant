namespace StellarisAssistant.Parser.Model;

/// <summary>
/// Species classes (the save's and the trait files' <c>class</c> / <c>species_class</c> codes) by their
/// in-game names. Phenotype traits are tied to classes (Camouflage: Aquatic, Arthropoid, Reptilian),
/// which matters most for Evolutionary Predators, who can take traits from other classes.
/// </summary>
public static class SpeciesClasses
{
  private static readonly Dictionary<string, string> Names = new(StringComparer.Ordinal)
  {
    ["MAM"] = "Mammalian",
    ["REP"] = "Reptilian",
    ["AVI"] = "Avian",
    ["ART"] = "Arthropoid",
    ["MOL"] = "Molluscoid",
    ["FUN"] = "Fungoid",
    ["PLANT"] = "Plantoid",
    ["LITHOID"] = "Lithoid",
    ["NECROID"] = "Necroid",
    ["AQUATIC"] = "Aquatic",
    ["TOX"] = "Toxoid",
    ["HUM"] = "Humanoid",
    ["INF"] = "Infernal",
    ["MACHINE"] = "Machine",
    ["ROBOT"] = "Robot",
  };

  /// <summary>The class's name; an unknown code (a pre-sapient or special class) is tidied up from its key.</summary>
  public static string Name(string code) =>
    code.Length == 0 ? string.Empty
    : Names.TryGetValue(code, out var name) ? name
    : Names.TryGetValue(code.StartsWith("PRE_", StringComparison.Ordinal) ? code[4..] : string.Empty, out var pre) ? pre
    : Localisation.LocalisationTable.Pretty(code.ToLowerInvariant());
}
