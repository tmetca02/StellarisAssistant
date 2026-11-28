using System.Reflection;

namespace StellarisAssistant.AI.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.AI and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.AI");

        Assert.Equal("StellarisAssistant.AI", assembly.GetName().Name);
    }
}
