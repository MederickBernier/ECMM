using ECMM.Inventory.Internal;

namespace ECMM.Inventory.Tests;

public sealed class InventoryServiceTests
{
    [Fact]
    public void GetAvailableQuantity_returns_known_stock()
    {
        var productId = Guid.NewGuid();

        var inventory = new InventoryService(
            new Dictionary<Guid, int>
            {
                [productId] = 25
            });

        var quantity = inventory.GetAvailableQuantity(productId);

        Assert.Equal(25, quantity);
    }

    [Fact]
    public void GetAvailableQuantity_returns_zero_for_unknown_product()
    {
        var inventory = new InventoryService(
            new Dictionary<Guid, int>());

        var quantity = inventory.GetAvailableQuantity(Guid.NewGuid());

        Assert.Equal(0, quantity);
    }

    [Fact]
    public void GetAvailableQuantity_rejects_empty_identifier()
    {
        var inventory = new InventoryService(
            new Dictionary<Guid, int>());

        Assert.Throws<ArgumentException>(
            () => inventory.GetAvailableQuantity(Guid.Empty));
    }

    [Fact]
    public void Constructor_rejects_negative_initial_stock()
    {
        var productId = Guid.NewGuid();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new InventoryService(
                new Dictionary<Guid, int>
                {
                    [productId] = -5
                }));
    }

    [Fact]
    public void Constructor_accepts_zero_initial_stock()
    {
        var productId = Guid.NewGuid();

        var inventory = new InventoryService(
            new Dictionary<Guid, int>
            {
                [productId] = 0
            });

        Assert.Equal(
            0,
            inventory.GetAvailableQuantity(productId));
    }
}