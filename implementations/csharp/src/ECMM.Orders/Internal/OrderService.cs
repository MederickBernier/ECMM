using ECMM.Catalog.Contracts;
using ECMM.Inventory.Contracts;
using ECMM.Orders.Contracts;

namespace ECMM.Orders.Internal;

public sealed class OrderService : IOrderService
{
    private readonly IProductCatalog _catalog;
    private readonly IInventoryReader _inventoryReader;
    private readonly IInventoryReservation _inventoryReservation;

    public OrderService(
        IProductCatalog catalog,
        IInventoryReader inventoryReader,
        IInventoryReservation inventoryReservation)
    {
        _catalog = catalog
            ?? throw new ArgumentNullException(nameof(catalog));

        _inventoryReader = inventoryReader
            ?? throw new ArgumentNullException(nameof(inventoryReader));

        _inventoryReservation = inventoryReservation
            ?? throw new ArgumentNullException(nameof(inventoryReservation));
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
                "Order quantity must be positive.");
        }

        var product = _catalog.GetProduct(productId);

        if (product is null)
        {
            throw new ProductNotFoundException(productId);
        }

        if (!_inventoryReservation.TryReserve(productId, quantity))
        {
            var available =
                _inventoryReader.GetAvailableQuantity(productId);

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