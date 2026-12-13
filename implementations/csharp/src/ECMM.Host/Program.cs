using ECMM.Catalog.Contracts;
using ECMM.Catalog.Internal;
using ECMM.Inventory.Contracts;
using ECMM.Inventory.Internal;
using ECMM.Orders.Contracts;
using ECMM.Orders.Internal;

// ---------------------------------------------------------
// ECMM-MFC — Application Composition Root
// ---------------------------------------------------------

// Application configuration / seed data
var productId = Guid.NewGuid();

var products = new[]
{
    new ProductInfo(
        productId,
        "Mechanical Keyboard",
        129.99m),

    new ProductInfo(
        Guid.NewGuid(),
        "Wireless Mouse",
        49.99m)
};

// ---------------------------------------------------------
// Compose business modules
// ---------------------------------------------------------

IProductCatalog catalog = new ProductCatalog(products);

var inventoryService = new InventoryService(
    new Dictionary<Guid, int>
    {
        [productId] = 10
    });

IInventoryReader inventoryReader = inventoryService;

IInventoryReservation inventoryReservation = inventoryService;

IOrderService orders = new OrderService(
    catalog,
    inventoryReader,
    inventoryReservation);

// ---------------------------------------------------------
// Execute business workflow
// ---------------------------------------------------------

Console.WriteLine("ECMM-MFC — Order Fulfillment");
Console.WriteLine("----------------------------");

try
{
    var order = orders.CreateOrder(
        productId,
        quantity: 3);

    Console.WriteLine("Order created successfully.");
    Console.WriteLine();

    Console.WriteLine($"Order ID:    {order.Id}");
    Console.WriteLine($"Product ID:  {order.ProductId}");
    Console.WriteLine($"Quantity:    {order.Quantity}");
    Console.WriteLine($"Unit price:  {order.UnitPrice:C}");
    Console.WriteLine($"Total price: {order.TotalPrice:C}");
}
catch (ProductNotFoundException exception)
{
    Console.Error.WriteLine(exception.Message);
}
catch (InsufficientStockException exception)
{
    Console.Error.WriteLine(exception.Message);
}