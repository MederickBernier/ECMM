namespace ECMM.Inventory.Contracts;

public interface IInventoryReservation
{
    bool TryReserve(Guid productId, int quantity);
}