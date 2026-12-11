using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using System.Text;
using System.Text.Json;

string connectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=npWnTOpJ5vr69Kvxnoa9WsjlsIMM8AYSnh25kX2ZscL7tEOZvvEpARmCsB4SfLzhunW0C9iH6BGF+ASt+lx5ig==;EndpointSuffix=core.windows.net";

string queueName = "order-events";

// Create Queue client
QueueClient queueClient = new(
    connectionString,
    queueName
);

Console.WriteLine("Order Subscriber started...");
Console.WriteLine("Waiting for events...");
Console.WriteLine("Press Ctrl+C to stop.");

while (true)
{
    QueueMessage[] messages =
        (await queueClient.ReceiveMessagesAsync(
            maxMessages: 10,
            visibilityTimeout: TimeSpan.FromSeconds(30)
        )).Value;

    foreach (QueueMessage message in messages)
    {
        try
        {
            string json = message.Body.ToString();

            // Handle Base64-encoded queue messages
            if (!json.TrimStart().StartsWith("{") &&
                !json.TrimStart().StartsWith("["))
            {
                json = Encoding.UTF8.GetString(
                    Convert.FromBase64String(json)
                );
            }

            using JsonDocument document =
                JsonDocument.Parse(json);

            JsonElement root = document.RootElement;

            // Handle individual events or event arrays
            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement eventItem
                    in root.EnumerateArray())
                {
                    ProcessEvent(eventItem);
                }
            }
            else
            {
                ProcessEvent(root);
            }

            // Delete message after successful processing
            await queueClient.DeleteMessageAsync(
                message.MessageId,
                message.PopReceipt
            );

            Console.WriteLine(
                "Message processed and deleted.");

            Console.WriteLine(
                "--------------------------------");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Processing failed: {ex.Message}");
        }
    }

    await Task.Delay(2000);
}

static void ProcessEvent(JsonElement eventData)
{
    string eventId =
        eventData.GetProperty("id").GetString()!;

    string eventType =
        eventData.GetProperty("eventType").GetString()!;

    JsonElement data =
        eventData.GetProperty("data");

    Console.WriteLine();
    Console.WriteLine("New Event Received!");
    Console.WriteLine($"Event ID: {eventId}");
    Console.WriteLine($"Event Type: {eventType}");

    if (eventType == "OrderCreated")
    {
        Console.WriteLine(
            $"Order ID: {data.GetProperty("OrderId")}");

        Console.WriteLine(
            $"Customer: {data.GetProperty("CustomerName")}");

        Console.WriteLine(
            $"Product: {data.GetProperty("Product")}");

        Console.WriteLine(
            $"Quantity: {data.GetProperty("Quantity")}");

        Console.WriteLine(
            $"Total Amount: {data.GetProperty("TotalAmount")}");

        Console.WriteLine(
            "Order processed successfully!");
    }
    else
    {
        Console.WriteLine($"Event received: {eventType}");
    }
}