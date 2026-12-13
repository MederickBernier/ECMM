using ECMM.Inventory.Contracts;

namespace ECMM.Inventory.Internal;

public sealed class InventoryReader: IInventoryReader
{
    public int GetAvailableQuantity(Guid productId)
    {
        return 0;
    }
}