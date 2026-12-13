using ECMM.Catalog.Contracts;
using ECMM.Inventory.Contracts;
using ECMM.Orders.Contracts;

namespace ECMM.Orders.Internal;

public sealed class OrderService : IOrderService
{
    private readonly IProductCatalog _catalog;
    private readonly IInventoryReader _inventory;

    public OrderService(
        IProductCatalog catalog,
        IInventoryReader inventory)
    {
        _catalog = catalog
            ?? throw new ArgumentNullException(nameof(catalog));

        _inventory = inventory
            ?? throw new ArgumentNullException(nameof(inventory));
    }

    public OrderInfo CreateOrder(Guid productId, int quantity)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product identifier cannot be empty.",
                nameof(productId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Order quantity must be greater than zero.");
        }

        var product = _catalog.GetProduct(productId);

        if (product is null)
        {
            throw new ProductNotFoundException(productId);
        }

        var available = _inventory.GetAvailableQuantity(productId);

        if (available < quantity)
        {
            throw new InsufficientStockException(
                productId,
                quantity,
                available);
        }

        return new OrderInfo(
            Guid.NewGuid(),
            productId,
            quantity,
            product.Price,
            product.Price * quantity);
    }
}