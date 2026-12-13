using Xunit;

namespace ECMM.ArchitectureTests;

public sealed class ModuleRegistrationTests
{
    [Fact]
    public void All_registered_modules_assemblies_must_be_loaded()
    {
        var loadedNames = ArchitectureFixture.Assemblies
            .Select(assembly => assembly.GetName().Name)
            .ToHashSet(StringComparer.Ordinal);
        
        foreach(var module in ArchitectureFixture.Modules)
        {
            Assert.Contains(module.AssemblyName, loadedNames);
        }
    }

    [Fact]
    public void Module_names_must_be_unique()
    {
        var names = ArchitectureFixture.Modules
            .Select(module => module.Name)
            .ToArray();
        
        Assert.Equal(
            names.Length,
            names.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Module_root_namespaces_must_be_unique()
    {
        var namespaces = ArchitectureFixture.Modules
            .Select(module => module.RootNamespace)
            .ToArray();
        
        Assert.Equal(
            namespaces.Length,
            namespaces.Distinct(StringComparer.Ordinal).Count());
    }
}