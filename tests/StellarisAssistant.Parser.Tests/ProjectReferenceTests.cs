using System.Reflection;

namespace StellarisAssistant.Parser.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.Parser and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.Parser");

        Assert.Equal("StellarisAssistant.Parser", assembly.GetName().Name);
    }
}
