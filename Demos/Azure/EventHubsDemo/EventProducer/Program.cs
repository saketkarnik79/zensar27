using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using System.Text.Json;

string connectionString = "Endpoint=sb://skzen27demoehns.servicebus.windows.net/;SharedAccessKeyName=producer-policy;SharedAccessKey=0Ch3U18xOSeJN6huLJz6TwhwGiz1IqCed+AEhDyanmY=;EntityPath=iot-telemetry-hub";

string eventHubName = "iot-telemetry-hub";

// Create Event Hubs producer client
await using EventHubProducerClient producer = new(
    connectionString,
    eventHubName
);

Random random = new();

Console.WriteLine("IoT Event Producer Started");
Console.WriteLine("--------------------------");

// Generate 20 telemetry events
for (int i = 1; i <= 20; i++)
{
    var telemetry = new
    {
        EventId = Guid.NewGuid().ToString(),
        DeviceId = $"Device-{random.Next(1, 4):D3}",
        Temperature = Math.Round(
            20 + random.NextDouble() * 30, 2),
        Humidity = random.Next(30, 90),
        Timestamp = DateTime.UtcNow
    };

    // Serialize telemetry to JSON
    string json = JsonSerializer.Serialize(telemetry);

    // Create event batch
    using EventDataBatch batch =
        await producer.CreateBatchAsync(
            new CreateBatchOptions
            {
                PartitionKey = telemetry.DeviceId
            });

    // Create EventData
    EventData eventData = new(
        BinaryData.FromString(json)
    );

    eventData.ContentType = "application/json";

    eventData.Properties["EventType"] =
        "TemperatureReading";

    // Add event to batch
    if (!batch.TryAdd(eventData))
    {
        throw new InvalidOperationException(
            "Event is too large for the batch.");
    }

    // Publish event
    await producer.SendAsync(batch);

    Console.WriteLine(
        $"Event {i} Published | " +
        $"{telemetry.DeviceId} | " +
        $"Temperature: {telemetry.Temperature} C | " +
        $"Humidity: {telemetry.Humidity}%");

    await Task.Delay(1000);
}

Console.WriteLine("--------------------------");
Console.WriteLine("All events published successfully!");
Console.ReadKey();