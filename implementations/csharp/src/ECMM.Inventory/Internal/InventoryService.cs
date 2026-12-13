using ECMM.Inventory.Contracts;

namespace ECMM.Inventory.Internal;

public sealed class InventoryService :
    IInventoryReader,
    IInventoryReservation
{
    private readonly object _sync = new();

    private readonly Dictionary<Guid, int> _availableStock;

    public InventoryService(
        IReadOnlyDictionary<Guid, int> initialStock)
    {
        ArgumentNullException.ThrowIfNull(initialStock);

        foreach (var (productId, quantity) in initialStock)
        {
            if (productId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Product identifier cannot be empty.",
                    nameof(initialStock));
            }

            if (quantity < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(initialStock),
                    "Initial stock cannot be negative.");
            }
        }

        _availableStock = new Dictionary<Guid, int>(initialStock);
    }

    public int GetAvailableQuantity(Guid productId)
    {
        ValidateProductId(productId);

        lock (_sync)
        {
            return _availableStock.GetValueOrDefault(productId);
        }
    }

    public bool TryReserve(Guid productId, int quantity)
    {
        ValidateProductId(productId);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Reservation quantity must be positive.");
        }

        lock (_sync)
        {
            if (!_availableStock.TryGetValue(
                    productId,
                    out var available))
            {
                return false;
            }

            if (available < quantity)
            {
                return false;
            }

            _availableStock[productId] = available - quantity;

            return true;
        }
    }

    private static void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product identifier cannot be empty.",
                nameof(productId));
        }
    }
}