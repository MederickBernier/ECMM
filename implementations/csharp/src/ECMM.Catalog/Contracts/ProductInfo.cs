namespace ECMM.Catalog.Contracts;

/// <summary>
/// Published product information.
/// Consumers must not depend on Catalog's internal product representation.
/// </summary>

public sealed record ProductInfo(
    Guid Id,
    string Name,
    decimal Price
);