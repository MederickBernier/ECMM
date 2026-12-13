using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;

using Xunit;

using static ArchUnitNET.Fluent.ArchRuleDefinition;
using ReflectionAssembly = System.Reflection.Assembly;

namespace ECMM.ArchitectureTests;

public sealed class ModuleIsolationTests
{
    private static readonly Architecture Architecture =
        new ArchLoader()
            .LoadAssemblies(
                ReflectionAssembly.Load("ECMM.Catalog"),
                ReflectionAssembly.Load("ECMM.Inventory"),
                ReflectionAssembly.Load("ECMM.Orders"))
            .Build();

    [Fact]
    public void Orders_must_not_depend_on_inventory_internals()
    {
        var inventoryInternals = Types()
            .That()
            .ResideInNamespaceMatching(
                @"^ECMM\.Inventory\.Internal(\.|$)");

        IArchRule rule = Types()
            .That()
            .ResideInNamespaceMatching(
                @"^ECMM\.Orders(\.|$)")
            .Should()
            .NotDependOnAny(inventoryInternals)
            .Because(
                "MFC-002: Orders must use Inventory's published contracts.");

        rule.Check(Architecture);
    }
}