using Xunit;

namespace ECMM.ArchitectureTests;

public sealed class ModuleDependencyTests
{
    [Fact]
    public void Business_module_dependencies_must_be_acyclic()
    {
        var modules = ArchitectureFixture.Modules;

        var assemblies = ArchitectureFixture.Assemblies
            .ToDictionary(
                assembly => assembly.GetName().Name!,
                StringComparer.Ordinal);

        var moduleNames = modules
            .Select(module => module.AssemblyName)
            .ToHashSet(StringComparer.Ordinal);

        var dependencies = modules.ToDictionary(
            module => module.AssemblyName,
            module => assemblies[module.AssemblyName]
                .GetReferencedAssemblies()
                .Select(reference => reference.Name!)
                .Where(moduleNames.Contains)
                .ToArray(),
            StringComparer.Ordinal);

        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);

        foreach (var module in dependencies.Keys)
        {
            Visit(module);
        }

        return;

        void Visit(string module)
        {
            if (visiting.Contains(module))
            {
                throw new Xunit.Sdk.XunitException(
                    $"MFC-004: Circular module dependency detected at '{module}'.");
            }

            if (visited.Contains(module))
                return;

            visiting.Add(module);

            foreach (var dependency in dependencies[module])
            {
                Visit(dependency);
            }

            visiting.Remove(module);
            visited.Add(module);
        }
    }
}