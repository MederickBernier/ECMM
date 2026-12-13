namespace ECMM.Orders.Contracts;

public interface IOrderService
{
    OrderInfo CreateOrder(Guid productId, int quantity);
}