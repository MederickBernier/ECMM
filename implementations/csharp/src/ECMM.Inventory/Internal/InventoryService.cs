using ECMM.Inventory.Contracts;

namespace ECMM.Inventory.Internal;

public sealed class InventoryService : IInventoryReader
{
    private readonly IReadOnlyDictionary<Guid, int> _stock;

    public InventoryService(IReadOnlyDictionary<Guid, int> initialStock)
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

        _stock = new Dictionary<Guid, int>(initialStock);
    }

    public int GetAvailableQuantity(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product identifier cannot be empty.",
                nameof(productId));
        }

        return _stock.GetValueOrDefault(productId);
    }
}