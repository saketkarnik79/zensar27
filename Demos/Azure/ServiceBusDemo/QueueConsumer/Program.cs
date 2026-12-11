
using Azure.Messaging.ServiceBus;
using ServiceBusDemo.Models;
using System.Text.Json;

Console.WriteLine("Azure Service Bus - Queue Consumer");
Console.WriteLine("----------------------------------");

string connectionString = "Endpoint=sb://skzen27demosb.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=KKFJeIJ7Kja5QYyJuLA5zr5y0tIHVpMG1+ASbEaAC40=";

string queueName = "orders-queue";

await using ServiceBusClient client =
    new ServiceBusClient(connectionString);

// Create receiver using Peek-Lock mode
await using ServiceBusReceiver receiver =
    client.CreateReceiver(
        queueName,
        new ServiceBusReceiverOptions
        {
            ReceiveMode = ServiceBusReceiveMode.PeekLock
        });

while (true)
{
    // Wait up to five seconds for a message
    ServiceBusReceivedMessage? message =
        await receiver.ReceiveMessageAsync(
            maxWaitTime: TimeSpan.FromSeconds(5));

    if (message == null)
    {
        Console.WriteLine("No messages available.");
        break;
    }

    try
    {
        Order order =
            JsonSerializer.Deserialize<Order>(
                message.Body.ToString())
            ?? throw new InvalidOperationException(
                "Invalid order message.");

        Console.WriteLine("\nProcessing order...");
        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Customer: {order.CustomerName}");
        Console.WriteLine($"Product: {order.ProductName}");
        Console.WriteLine($"Quantity: {order.Quantity}");
        Console.WriteLine($"Amount: {order.TotalAmount}");
        Console.WriteLine($"Delivery Count: {message.DeliveryCount}");

        // Simulate order processing
        await Task.Delay(2000);

        // Complete message after successful processing
        await receiver.CompleteMessageAsync(message);

        Console.WriteLine(
            "Order processed and message completed.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Processing failed: {ex.Message}");

        // Release message for retry
        await receiver.AbandonMessageAsync(message);

        Console.WriteLine(
            "Message abandoned for retry.");
    }
}

Console.WriteLine("\nConsumer execution completed.");
Console.ReadKey();