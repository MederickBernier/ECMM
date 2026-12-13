using ECMM.Catalog.Contracts;

namespace ECMM.Catalog.Internal;

/// <summary>
/// Internal implementation of the Catalog contract.
/// </summary>
public sealed class ProductCatalog : IProductCatalog
{
    private readonly IReadOnlyDictionary<Guid, ProductInfo> _products;

    public ProductCatalog(IEnumerable<ProductInfo> products)
    {
        ArgumentNullException.ThrowIfNull(products);

        _products = products.ToDictionary(
            product => product.Id);
    }

    public ProductInfo? GetProduct(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product identifier cannot be empty.",
                nameof(productId));
        }

        return _products.GetValueOrDefault(productId);
    }
}