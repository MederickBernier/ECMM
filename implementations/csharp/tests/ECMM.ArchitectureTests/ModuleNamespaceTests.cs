using Xunit;

namespace ECMM.ArchitectureTests;

public sealed class ModuleNamespaceTests
{
    [Theory]
    [MemberData(nameof(RegisteredModules))]
    public void Business_types_must_reside_within_their_module_namespace(
        string assemblyName,
        string rootNamespace)
    {
        var assembly = ArchitectureFixture.Assemblies
            .Single(assembly =>
                assembly.GetName().Name == assemblyName);

        var invalidTypes = assembly
            .GetTypes()
            .Where(type =>
                type.Namespace is null ||
                (
                    type.Namespace != rootNamespace &&
                    !type.Namespace.StartsWith(
                        rootNamespace + ".",
                        StringComparison.Ordinal)
                ))
            .Select(type => type.FullName)
            .ToArray();

        Assert.True(
            invalidTypes.Length == 0,
            $"MFC-001: Types outside module namespace '{rootNamespace}': " +
            string.Join(", ", invalidTypes));
    }

    public static IEnumerable<object[]> RegisteredModules()
    {
        foreach (var module in ArchitectureFixture.Modules)
        {
            yield return
            [
                module.AssemblyName,
                module.RootNamespace
            ];
        }
    }
}