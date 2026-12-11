
using Azure.Messaging.ServiceBus;
using System.Text.Json;

Console.WriteLine("Azure Service Bus - Topic Subscriber");
Console.WriteLine("------------------------------------");

string connectionString = "Endpoint=sb://skzen27demosb.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=KKFJeIJ7Kja5QYyJuLA5zr5y0tIHVpMG1+ASbEaAC40=";

string topicName = "orders-topic";

Console.WriteLine("Select a subscription:");
Console.WriteLine("1. Payment Service");
Console.WriteLine("2. Inventory Service");
Console.WriteLine("3. Notification Service");

Console.Write("Enter choice: ");

string? choice = Console.ReadLine();

string subscriptionName = choice switch
{
    "1" => "payment-sub",
    "2" => "inventory-sub",
    "3" => "notification-sub",
    _ => throw new InvalidOperationException(
        "Invalid subscription.")
};

await using ServiceBusClient client =
    new ServiceBusClient(connectionString);

await using ServiceBusReceiver receiver =
    client.CreateReceiver(
        topicName,
        subscriptionName,
        new ServiceBusReceiverOptions
        {
            ReceiveMode =
                ServiceBusReceiveMode.PeekLock
        });

Console.WriteLine(
    $"\nConnected to: {subscriptionName}");

while (true)
{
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
        using JsonDocument document =
            JsonDocument.Parse(message.Body.ToString());

        string? orderId =
            document.RootElement
                .GetProperty("OrderId")
                .GetString();

        Console.WriteLine(
            $"Received order: {orderId}");

        Console.WriteLine(
            $"Message: {message.Body}");

        switch (subscriptionName)
        {
            case "payment-sub":
                Console.WriteLine(
                    "Processing customer payment...");
                break;

            case "inventory-sub":
                Console.WriteLine(
                    "Updating product inventory...");
                break;

            case "notification-sub":
                Console.WriteLine(
                    "Sending order confirmation...");
                break;
        }

        await Task.Delay(2000);

        await receiver.CompleteMessageAsync(message);

        Console.WriteLine(
            "Message processed successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);

        await receiver.AbandonMessageAsync(message);
    }
}
Console.ReadKey();