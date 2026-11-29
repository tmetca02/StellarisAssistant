using StellarisAssistant.Parser.Model;
using StellarisAssistant.Rules.Intel;

namespace StellarisAssistant.Rules.Tests;

public class IntelFilterTests
{
  [Theory]
  [InlineData(0, 0)]
  [InlineData(9.9, 0)]
  [InlineData(10, 1)]
  [InlineData(29.9, 2)]
  [InlineData(30, 3)]
  [InlineData(98.5, 9)]
  [InlineData(99, 10)]
  [InlineData(100, 10)]
  public void Maps_intel_to_levels(double intel, int level) => Assert.Equal(level, IntelFilter.Level(intel));

  [Fact]
  public void Hides_powers_below_their_tier()
  {
    Neighbor Met(double intel) => new("3", "Kazon", "default", [], "", -20, 0, 0, 0, 5000, 300, 80, false, [], intel);

    var low = IntelFilter.Apply(Met(25));
    Assert.Null(low.MilitaryPower);
    Assert.Null(low.EconomyPower);
    Assert.Null(low.TechPower);
    Assert.Equal(-20, low.Opinion); // opinion is always shown after first contact

    var medium = IntelFilter.Apply(Met(30));
    Assert.Equal(5000, medium.MilitaryPower);
    Assert.Equal(300, medium.EconomyPower);
    Assert.Equal(80, medium.TechPower);
  }
}
