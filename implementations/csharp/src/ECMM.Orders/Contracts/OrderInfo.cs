namespace ECMM.Orders.Contracts;

public sealed record OrderInfo(
    Guid Id,
    Guid ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice
);