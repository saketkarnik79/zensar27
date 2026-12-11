
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using OrderProducer.Models;
using System.Text.Json;

Console.WriteLine("Azure Queue Storage - Order Producer");
Console.WriteLine("------------------------------------");

string connectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=G/6wuJDajP9eyUdyvy+C8chfKU1OOUY5UDJSqF2Gf6CF4B86iFYzAPtlmssOO76lQAwVG5oycETK+AStH5yhTA==;EndpointSuffix=core.windows.net";

string queueName = "orders";

// Create QueueClient
QueueClient queueClient = new QueueClient(
    connectionString,
    queueName);

// Create queue if it does not exist
await queueClient.CreateIfNotExistsAsync();

Console.WriteLine($"Connected to queue: {queueName}");

// Create sample orders
List<Order> orders = new()
{
    new Order
    {
        OrderId = "ORD-1001",
        CustomerName = "Rahul Sharma",
        ProductName = "Laptop",
        Quantity = 1,
        TotalAmount = 55000,
        OrderDate = DateTime.UtcNow
    },

    new Order
    {
        OrderId = "ORD-1002",
        CustomerName = "Priya Patel",
        ProductName = "Mobile Phone",
        Quantity = 2,
        TotalAmount = 40000,
        OrderDate = DateTime.UtcNow
    },

    new Order
    {
        OrderId = "ORD-1003",
        CustomerName = "Amit Shah",
        ProductName = "Headphones",
        Quantity = 3,
        TotalAmount = 9000,
        OrderDate = DateTime.UtcNow
    }
};

// Send orders to Azure Queue Storage
foreach (Order order in orders)
{
    string message = JsonSerializer.Serialize(order);

    SendReceipt receipt =
        (await queueClient.SendMessageAsync(message)).Value;

    Console.WriteLine(
        $"Order sent: {order.OrderId}");

    Console.WriteLine(
        $"Message ID: {receipt.MessageId}");
}

// Get approximate message count
QueueProperties properties =
    (await queueClient.GetPropertiesAsync()).Value;

Console.WriteLine(
    $"Approximate queue count: " +
    $"{properties.ApproximateMessagesCount}");

Console.WriteLine("All orders submitted successfully.");
Console.ReadKey();