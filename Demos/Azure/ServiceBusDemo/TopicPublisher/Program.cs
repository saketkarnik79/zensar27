
using Azure.Messaging.ServiceBus;
using System.Text.Json;

Console.WriteLine("Azure Service Bus - Topic Publisher");
Console.WriteLine("-----------------------------------");

string connectionString = "Endpoint=sb://skzen27demosb.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=KKFJeIJ7Kja5QYyJuLA5zr5y0tIHVpMG1+ASbEaAC40=";

string topicName = "orders-topic";

await using ServiceBusClient client =
    new ServiceBusClient(connectionString);

await using ServiceBusSender sender =
    client.CreateSender(topicName);

var order = new
{
    OrderId = "ORD-2001",
    CustomerName = "Rahul Sharma",
    ProductName = "Laptop",
    Quantity = 1,
    TotalAmount = 55000,
    OrderDate = DateTime.UtcNow
};

string json = JsonSerializer.Serialize(order);

ServiceBusMessage message =
    new ServiceBusMessage(json)
    {
        MessageId = order.OrderId,
        ContentType = "application/json",
        Subject = "NewOrder"
    };

message.ApplicationProperties["OrderType"] =
    "Online";

message.ApplicationProperties["TotalAmount"] =
    55000.0;

await sender.SendMessageAsync(message);

Console.WriteLine(
    $"Order published: {order.OrderId}");

Console.WriteLine(
    $"Published to topic: {topicName}");
Console.ReadKey();