using System.Reflection;

namespace StellarisAssistant.Seeder.Tests;

public class ProjectReferenceTests
{
    // Placeholder: proves the test project builds, references StellarisAssistant.Seeder and runs.
    // Replace with real tests as the library gets code.
    [Fact]
    public void Library_assembly_loads()
    {
        var assembly = Assembly.Load("StellarisAssistant.Seeder");

        Assert.Equal("StellarisAssistant.Seeder", assembly.GetName().Name);
    }
}
