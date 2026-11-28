using System.Reflection;

namespace StellarisAssistant.UI.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.UI and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.UI");

        Assert.Equal("StellarisAssistant.UI", assembly.GetName().Name);
    }
}
