using System.Text.RegularExpressions;

using ArchUnitNET.Fluent;
using ArchUnitNET.xUnit;

using Xunit;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace ECMM.ArchitectureTests;

public sealed class ModuleIsolationTests
{
    public static IEnumerable<object[]> ModulePairs()
    {
        foreach (var consumer in ArchitectureFixture.Modules)
        {
            foreach (var provider in ArchitectureFixture.Modules)
            {
                if (consumer.Name == provider.Name)
                    continue;

                yield return [consumer, provider];
            }
        }
    }

    [Theory]
    [MemberData(nameof(ModulePairs))]
    public void Modules_must_not_access_other_module_internals(
        ModuleDefinition consumer,
        ModuleDefinition provider)
    {
        var consumerPattern =
            $"^{Regex.Escape(consumer.RootNamespace)}(\\.|$)";

        var internalPattern =
            $"^{Regex.Escape(provider.InternalNamespace)}(\\.|$)";

        var forbiddenInternals = Types()
            .That()
            .ResideInNamespaceMatching(internalPattern);

        IArchRule rule = Types()
            .That()
            .ResideInNamespaceMatching(consumerPattern)
            .Should()
            .NotDependOnAny(forbiddenInternals)
            .Because(
                $"MFC-002: {consumer.Name} must not depend on " +
                $"{provider.Name}'s internal implementation.")
            .WithoutRequiringPositiveResults();

        rule.Check(ArchitectureFixture.Architecture);

        rule.Check(ArchitectureFixture.Architecture);
    }
}