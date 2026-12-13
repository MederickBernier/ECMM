using ECMM.Catalog.Contracts;
using ECMM.Inventory.Contracts;
using ECMM.Orders.Contracts;
using ECMM.Orders.Internal;

namespace ECMM.Orders.Tests;

public sealed class OrderServiceTests
{
    private readonly Guid _productId = Guid.NewGuid();

    [Fact]
    public void CreateOrder_creates_order_when_stock_is_sufficient()
    {
        var service = CreateService(
            productExists: true,
            availableStock: 10);

        var order = service.CreateOrder(_productId, 3);

        Assert.Equal(_productId, order.ProductId);
        Assert.Equal(3, order.Quantity);
        Assert.Equal(25m, order.UnitPrice);
        Assert.Equal(75m, order.TotalPrice);
        Assert.NotEqual(Guid.Empty, order.Id);
    }

    [Fact]
    public void CreateOrder_rejects_unknown_product()
    {
        var service = CreateService(
            productExists: false,
            availableStock: 10);

        Assert.Throws<ProductNotFoundException>(
            () => service.CreateOrder(_productId, 1));
    }

    [Fact]
    public void CreateOrder_rejects_insufficient_stock()
    {
        var service = CreateService(
            productExists: true,
            availableStock: 2);

        var exception = Assert.Throws<InsufficientStockException>(
            () => service.CreateOrder(_productId, 5));

        Assert.Equal(5, exception.Requested);
        Assert.Equal(2, exception.Available);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateOrder_rejects_invalid_quantity(int quantity)
    {
        var service = CreateService(
            productExists: true,
            availableStock: 10);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.CreateOrder(_productId, quantity));
    }

    [Fact]
    public void CreateOrder_rejects_empty_product_identifier()
    {
        var service = CreateService(
            productExists: true,
            availableStock: 10);

        Assert.Throws<ArgumentException>(
            () => service.CreateOrder(Guid.Empty, 1));
    }

    private OrderService CreateService(
        bool productExists,
        int availableStock)
    {
        var catalog = new FakeCatalog(
            productExists
                ? new ProductInfo(_productId, "Test Product", 25m)
                : null);

        var inventory = new FakeInventory(availableStock);

        return new OrderService(
            catalog,
            inventory,
            inventory);
    }

    private sealed class FakeCatalog(ProductInfo? product)
        : IProductCatalog
    {
        public ProductInfo? GetProduct(Guid productId)
        {
            return product;
        }
    }

    private sealed class FakeInventory(int availableStock) :
    IInventoryReader,
    IInventoryReservation
    {
        private int _available = availableStock;

        public int GetAvailableQuantity(Guid productId)
        {
            return _available;
        }

        public bool TryReserve(Guid productId, int quantity)
        {
            if (_available < quantity)
            {
                return false;
            }

            _available -= quantity;

            return true;
        }
    }

    [Fact]
    public void CreateOrder_reserves_requested_stock()
    {
        var productId = Guid.NewGuid();

        var catalog = new FakeCatalog(
            new ProductInfo(
                productId,
                "Test Product",
                25m));

        var inventory = new FakeInventory(10);

        var service = new OrderService(
            catalog,
            inventory,
            inventory);

        var order = service.CreateOrder(productId, 4);

        Assert.Equal(4, order.Quantity);
        Assert.Equal(6, inventory.GetAvailableQuantity(productId));
    }
}