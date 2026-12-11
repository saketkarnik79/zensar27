
using Azure.Messaging.ServiceBus;
using ServiceBusDemo.Models;
using System.Text.Json;

Console.WriteLine("Azure Service Bus - Queue Producer");
Console.WriteLine("----------------------------------");

string connectionString = "Endpoint=sb://skzen27demosb.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=KKFJeIJ7Kja5QYyJuLA5zr5y0tIHVpMG1+ASbEaAC40=";

string queueName = "orders-queue";

// Create Service Bus client
await using ServiceBusClient client =
    new ServiceBusClient(connectionString);

// Create message sender
await using ServiceBusSender sender =
    client.CreateSender(queueName);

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

foreach (Order order in orders)
{
    string json = JsonSerializer.Serialize(order);

    ServiceBusMessage message =
        new ServiceBusMessage(json)
        {
            MessageId = order.OrderId,
            ContentType = "application/json",
            Subject = "NewOrder"
        };

    // Add custom message properties
    message.ApplicationProperties["OrderType"] =
        "Online";

    message.ApplicationProperties["TotalAmount"] =
        (double)order.TotalAmount;

    // Send message
    await sender.SendMessageAsync(message);

    Console.WriteLine(
        $"Order sent: {order.OrderId}");
}

Console.WriteLine(
    "All messages sent successfully.");
Console.ReadKey();