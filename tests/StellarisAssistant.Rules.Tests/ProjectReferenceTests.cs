using System.Reflection;

namespace StellarisAssistant.Rules.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.Rules and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.Rules");

        Assert.Equal("StellarisAssistant.Rules", assembly.GetName().Name);
    }
}
