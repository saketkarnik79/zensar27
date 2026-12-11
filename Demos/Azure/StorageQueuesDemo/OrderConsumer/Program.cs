
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using OrderConsumer.Models;
using System.Text.Json;

Console.WriteLine("Azure Queue Storage - Order Consumer");
Console.WriteLine("------------------------------------");

string connectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=G/6wuJDajP9eyUdyvy+C8chfKU1OOUY5UDJSqF2Gf6CF4B86iFYzAPtlmssOO76lQAwVG5oycETK+AStH5yhTA==;EndpointSuffix=core.windows.net";

string queueName = "orders";

QueueClient queueClient = new QueueClient(
    connectionString,
    queueName);

await queueClient.CreateIfNotExistsAsync();

Console.WriteLine($"Connected to queue: {queueName}");

while (true)
{
    // Receive one message at a time
    QueueMessage[] messages =
        (await queueClient.ReceiveMessagesAsync(
            maxMessages: 1,
            visibilityTimeout: TimeSpan.FromSeconds(30)
        )).Value;

    if (messages.Length == 0)
    {
        Console.WriteLine("No visible messages remaining.");
        break;
    }

    QueueMessage message = messages[0];

    try
    {
        // Deserialize JSON
        Order order =
            JsonSerializer.Deserialize<Order>(
                message.MessageText)
            ?? throw new InvalidOperationException(
                "Invalid order message.");

        Console.WriteLine("\nProcessing order...");
        Console.WriteLine($"Order ID: {order.OrderId}");
        Console.WriteLine($"Customer: {order.CustomerName}");
        Console.WriteLine($"Product: {order.ProductName}");
        Console.WriteLine($"Quantity: {order.Quantity}");
        Console.WriteLine($"Amount: {order.TotalAmount}");
        Console.WriteLine($"Dequeue Count: {message.DequeueCount}");

        // Simulate order processing
        await Task.Delay(2000);

        Console.WriteLine("Order processed successfully.");

        // Delete message after successful processing
        await queueClient.DeleteMessageAsync(
            message.MessageId,
            message.PopReceipt);

        Console.WriteLine("Message deleted from queue.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Processing failed: {ex.Message}");

        Console.WriteLine(
            "Message will become visible again.");

        // Do not delete a failed message
    }
}

Console.WriteLine("\nConsumer execution completed.");
Console.ReadKey();