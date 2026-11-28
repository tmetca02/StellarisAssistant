using System.Reflection;

namespace StellarisAssistant.Board.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.Board and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.Board");

        Assert.Equal("StellarisAssistant.Board", assembly.GetName().Name);
    }
}
