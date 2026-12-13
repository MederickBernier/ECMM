namespace ECMM.Inventory.Contracts;

public interface IInventoryReader
{
    int GetAvailableQuantity(Guid productId);
}