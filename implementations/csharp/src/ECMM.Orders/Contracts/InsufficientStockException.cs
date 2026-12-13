namespace ECMM.Orders.Contracts;

public sealed class InsufficientStockException : Exception
{
    public InsufficientStockException(
        Guid productId,
        int requested,
        int available
    ) : base(
        $"Insufficient stock for product '{productId}'." +
        $"Requested: {requested}, Available: {available}."
    )
    {
        ProductId = productId;
        Requested = requested;
        Available = available;
    }

    public Guid ProductId { get; }
    public int Requested { get; }
    public int Available { get; }
}