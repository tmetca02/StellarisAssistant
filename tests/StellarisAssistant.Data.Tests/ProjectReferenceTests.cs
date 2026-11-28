using System.Reflection;

namespace StellarisAssistant.Data.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.Data and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.Data");

        Assert.Equal("StellarisAssistant.Data", assembly.GetName().Name);
    }
}
