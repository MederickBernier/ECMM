namespace ECMM.ArchitectureTests;

/// <summary>
/// Describes a business module for architectural verification.
/// This is test infrastructure, not a runtime module registry.
/// </summary>

public sealed record ModuleDefinition(
    string Name,
    string AssemblyName,
    string RootNamespace)
{
    public string InternalNamespace => $"{RootNamespace}.Internal";
    public string ContractNamespace => $"{RootNamespace}.Contracts";
}