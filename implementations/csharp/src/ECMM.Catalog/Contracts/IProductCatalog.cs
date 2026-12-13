namespace ECMM.Catalog.Contracts;

/// <summary>
/// Public capabilities exposed by the Catalog module
/// </summary>

public interface IProductCatalog
{
    ProductInfo? GetProduct(Guid productId);
}