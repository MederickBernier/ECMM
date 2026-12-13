using Xunit;

namespace ECMM.ArchitectureTests;

public sealed class ModuleCoverageTests
{
    private static readonly string RepositoryRoot =
        FindRepositoryRoot();

    [Fact]
    public void Every_business_project_must_be_registered()
    {
        var sourceDirectory = Path.Combine(
            RepositoryRoot,
            "implementations",
            "csharp",
            "src");

        var businessProjects = Directory
            .EnumerateFiles(
                sourceDirectory,
                "ECMM.*.csproj",
                SearchOption.AllDirectories)
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => name != "ECMM.Host")
            .ToHashSet(StringComparer.Ordinal);

        var registeredModules = ArchitectureFixture.Modules
            .Select(module => module.AssemblyName)
            .ToHashSet(StringComparer.Ordinal);

        Assert.True(
            businessProjects.SetEquals(registeredModules),
            $"MFC-001: Module registration mismatch. " +
            $"Discovered: {string.Join(", ", businessProjects)}. " +
            $"Registered: {string.Join(", ", registeredModules)}.");
    }

    [Fact]
    public void Every_registered_module_must_have_declared_boundaries()
    {
        foreach (var module in ArchitectureFixture.Modules)
        {
            Assert.False(string.IsNullOrWhiteSpace(module.Name));
            Assert.False(string.IsNullOrWhiteSpace(module.AssemblyName));
            Assert.False(string.IsNullOrWhiteSpace(module.RootNamespace));

            Assert.NotEqual(
                module.ContractNamespace,
                module.InternalNamespace);
        }
    }

    [Fact]
    public void Every_registered_module_must_have_a_project()
    {
        foreach (var module in ArchitectureFixture.Modules)
        {
            var projectPath = Path.Combine(
                RepositoryRoot,
                "implementations",
                "csharp",
                "src",
                module.AssemblyName,
                $"{module.AssemblyName}.csproj");

            Assert.True(
                File.Exists(projectPath),
                $"MFC-001: Missing project for module '{module.Name}'.");
        }
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(
            AppContext.BaseDirectory);

        while (directory is not null)
        {
            var specificationDirectory = Path.Combine(
                directory.FullName,
                "specification");

            var implementationDirectory = Path.Combine(
                directory.FullName,
                "implementations");

            if (Directory.Exists(specificationDirectory) &&
                Directory.Exists(implementationDirectory))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Unable to locate the ECMM repository root.");
    }
}