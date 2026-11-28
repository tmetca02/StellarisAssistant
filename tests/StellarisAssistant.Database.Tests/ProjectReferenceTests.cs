using System.Reflection;

namespace StellarisAssistant.Database.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.Database and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.Database");

        Assert.Equal("StellarisAssistant.Database", assembly.GetName().Name);
    }
}
