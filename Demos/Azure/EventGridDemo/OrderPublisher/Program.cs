using Azure;
using Azure.Messaging.EventGrid;

string endpoint = "https://skzen27-order-events-topic.centralindia-1.eventgrid.azure.net/api/events";
string accessKey = "CNYpyGvFeTaCpMY2hK4LMZO9udLskZnb7Mcy6IU6L3LS3ShxABgiJQQJ99CLACGhslBXJ3w3AAABAZEGtdAM";

// Create Event Grid publisher client
EventGridPublisherClient client = new(
    new Uri(endpoint),
    new AzureKeyCredential(accessKey)
);

// Create sample order
var order = new
{
    OrderId = "ORD-1002",
    CustomerName = "Rohan K",
    Product = "iPhone",
    Quantity = 1,
    TotalAmount = 160000,
    OrderDate = DateTime.UtcNow
};

// Create Event Grid event
EventGridEvent orderEvent = new(
    subject: $"orders/{order.OrderId}",
    eventType: "OrderCreated",
    dataVersion: "1.0",
    data: order
);

// Publish event
Console.WriteLine("Publishing order event...");

await client.SendEventAsync(orderEvent);

Console.WriteLine("Event published successfully!");
Console.WriteLine($"Event ID: {orderEvent.Id}");
Console.WriteLine($"Event Type: {orderEvent.EventType}");
Console.WriteLine($"Order ID: {order.OrderId}");

var payment = new
{
    OrderId = "ORD-1001",
    PaymentId = "PAY-501",
    Amount = 120000,
    Status = "Success"
};

EventGridEvent paymentEvent = new(
    subject: "orders/ORD-1001/payment",
    eventType: "PaymentCompleted",
    dataVersion: "1.0",
    data: payment
);

var shipment = new
{
    OrderId = "ORD-1001",
    ShipmentId = "SHIP-901",
    Status = "Dispatched"
};

EventGridEvent shipmentEvent = new(
    subject: "orders/ORD-1001/shipment",
    eventType: "OrderShipped",
    dataVersion: "1.0",
    data: shipment
);

await client.SendEventsAsync(
    new[] { paymentEvent, shipmentEvent }
);

Console.WriteLine("Additional events published!");

Console.ReadKey();