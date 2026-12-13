namespace ECMM.Orders.Internal;

/// <summary>
/// Internal application service responsible for order operations.
/// Business behaviour will be introduced incrementally through TDD
/// </summary>

public sealed class OrderService
{
    public Guid CreateOrderId()
    {
        return Guid.NewGuid();
    }
}