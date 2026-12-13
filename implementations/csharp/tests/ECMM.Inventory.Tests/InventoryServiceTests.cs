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

    [Fact]
    public void TryReserve_reduces_available_stock()
    {
        var productId = Guid.NewGuid();

        var inventory = new InventoryService(
            new Dictionary<Guid, int>
            {
                [productId] = 10
            });

        var reserved = inventory.TryReserve(productId, 4);

        Assert.True(reserved);
        Assert.Equal(6, inventory.GetAvailableQuantity(productId));
    }

    [Fact]
    public void TryReserve_rejects_insufficient_stock()
    {
        var productId = Guid.NewGuid();

        var inventory = new InventoryService(
            new Dictionary<Guid, int>
            {
                [productId] = 3
            });

        var reserved = inventory.TryReserve(productId, 5);

        Assert.False(reserved);
        Assert.Equal(3, inventory.GetAvailableQuantity(productId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void TryReserve_rejects_invalid_quantity(int quantity)
    {
        var inventory = new InventoryService(
            new Dictionary<Guid, int>());

        Assert.Throws<ArgumentOutOfRangeException>(
            () => inventory.TryReserve(Guid.NewGuid(), quantity));
    }

    [Fact]
    public void TryReserve_returns_false_for_unknown_product()
    {
        var inventory = new InventoryService(
            new Dictionary<Guid, int>());

        var reserved = inventory.TryReserve(Guid.NewGuid(), 1);

        Assert.False(reserved);
    }

    [Fact]
    public void TryReserve_rejects_empty_product_identifier()
    {
        var inventory = new InventoryService(
            new Dictionary<Guid, int>());

        Assert.Throws<ArgumentException>(
            () => inventory.TryReserve(Guid.Empty, 1));
    }

    [Fact]
    public async Task Concurrent_reservations_cannot_exceed_stock()
    {
        var productId = Guid.NewGuid();

        var inventory = new InventoryService(
            new Dictionary<Guid, int>
            {
                [productId] = 10
            });

        var attempts = Enumerable.Range(0, 100)
            .Select(_ => Task.Run(
                () => inventory.TryReserve(productId, 1)));

        var results = await Task.WhenAll(attempts);

        Assert.Equal(10, results.Count(success => success));
        Assert.Equal(0, inventory.GetAvailableQuantity(productId));
    }
}