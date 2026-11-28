using System.Reflection;

namespace StellarisAssistant.Core.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.Core and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.Core");

        Assert.Equal("StellarisAssistant.Core", assembly.GetName().Name);
    }
}
