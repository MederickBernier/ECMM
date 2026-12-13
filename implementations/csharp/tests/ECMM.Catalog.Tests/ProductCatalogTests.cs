using ECMM.Catalog.Contracts;
using ECMM.Catalog.Internal;

namespace ECMM.Catalog.Tests;

public sealed class ProductCatalogTests
{
    [Fact]
    public void GetProduct_returns_existing_product()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var product = new ProductInfo(
            productId,
            "Mechanical Keyboard",
            129.99m);

        var catalog = new ProductCatalog([product]);

        // Act
        var result = catalog.GetProduct(productId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(productId, result.Id);
        Assert.Equal("Mechanical Keyboard", result.Name);
        Assert.Equal(129.99m, result.Price);
    }

    [Fact]
    public void GetProduct_returns_null_when_product_does_not_exist()
    {
        // Arrange
        var catalog = new ProductCatalog([]);

        // Act
        var result = catalog.GetProduct(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetProduct_rejects_empty_product_identifier()
    {
        // Arrange
        var catalog = new ProductCatalog([]);

        // Act
        var exception = Record.Exception(
            () => catalog.GetProduct(Guid.Empty));

        // Assert
        Assert.IsType<ArgumentException>(exception);
    }
}