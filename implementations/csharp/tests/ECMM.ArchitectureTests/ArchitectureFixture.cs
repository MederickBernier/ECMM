using System.Reflection;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;

using ReflectionAssembly = System.Reflection.Assembly;

namespace ECMM.ArchitectureTests;

/// <summary>
/// Centralizes architectural module definitions and assembly loading.
/// </summary>

public static class ArchitectureFixture
{
    public static readonly IReadOnlyList<ModuleDefinition> Modules =
    [
      new ("Catalog", "ECMM.Catalog", "ECMM.Catalog"),
      new ("Inventory", "ECMM.Inventory", "ECMM.Inventory"),
      new ("Orders", "ECMM.Orders", "ECMM.Orders")
    ];

    public static readonly IReadOnlyList<ReflectionAssembly> Assemblies =
        Modules
            .Select(module => ReflectionAssembly.Load(module.AssemblyName))
            .ToArray();

    public static readonly Architecture Architecture =
        new ArchLoader()
            .LoadAssemblies(Assemblies.ToArray())
            .Build();
}