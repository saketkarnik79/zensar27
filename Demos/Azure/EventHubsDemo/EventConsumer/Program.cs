using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Consumer;
using Azure.Messaging.EventHubs.Processor;
using Azure.Storage.Blobs;
using System.Text.Json;

string eventHubConnectionString = "Endpoint=sb://skzen27demoehns.servicebus.windows.net/;SharedAccessKeyName=consumer-policy;SharedAccessKey=NxKwVZr8IUCQxs7H3ImV/e5Swu7lyIxrk+AEhNnh440=;EntityPath=iot-telemetry-hub";

string storageConnectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=npWnTOpJ5vr69Kvxnoa9WsjlsIMM8AYSnh25kX2ZscL7tEOZvvEpARmCsB4SfLzhunW0C9iH6BGF+ASt+lx5ig==;EndpointSuffix=core.windows.net";

string eventHubName = "iot-telemetry-hub";

string consumerGroup = "monitoring-group";

string containerName = "checkpoints";

// Create Blob Storage client
BlobContainerClient storageClient = new(
    storageConnectionString,
    containerName
);

await storageClient.CreateIfNotExistsAsync();

// Configure event processor
EventProcessorClientOptions options = new()
{
    Identifier = $"IoT-Consumer-{Guid.NewGuid():N}"
};

// Create event processor
EventProcessorClient processor = new(
    storageClient,
    consumerGroup,
    eventHubConnectionString,
    eventHubName,
    options
);

// Start from earliest retained event
// when no checkpoint exists
processor.PartitionInitializingAsync += args =>
{
    args.DefaultStartingPosition = EventPosition.Earliest;

    Console.WriteLine(
        $"Initializing partition: {args.PartitionId}");

    return Task.CompletedTask;
};

// Register event processing handler
processor.ProcessEventAsync += ProcessEventHandler;

// Register error handler
processor.ProcessErrorAsync += ProcessErrorHandler;

// Start processing
await processor.StartProcessingAsync();

Console.WriteLine("IoT Event Consumer Started");
Console.WriteLine("Waiting for telemetry events...");
Console.WriteLine("Press Ctrl+C to stop.");
Console.WriteLine("--------------------------------");

using CancellationTokenSource cts = new();

Console.CancelKeyPress += (_, args) =>
{
    args.Cancel = true;
    cts.Cancel();
};

try
{
    await Task.Delay(
        Timeout.Infinite,
        cts.Token
    );
}
catch (OperationCanceledException)
{
    Console.WriteLine("Stopping consumer...");
}
finally
{
    await processor.StopProcessingAsync();
}

// Event processing handler
static async Task ProcessEventHandler(
    ProcessEventArgs args)
{
    if (!args.HasEvent)
        return;

    try
    {
        string json = args.Data.EventBody.ToString();

        using JsonDocument document =
            JsonDocument.Parse(json);

        JsonElement telemetry = document.RootElement;

        string deviceId =
            telemetry.GetProperty("DeviceId").GetString()!;

        double temperature =
            telemetry.GetProperty("Temperature").GetDouble();

        int humidity =
            telemetry.GetProperty("Humidity").GetInt32();

        Console.WriteLine(
            $"Partition: {args.Partition.PartitionId}");

        Console.WriteLine(
            $"Sequence Number: {args.Data.SequenceNumber}");

        Console.WriteLine($"Device: {deviceId}");

        Console.WriteLine(
            $"Temperature: {temperature} C");

        Console.WriteLine($"Humidity: {humidity}%");

        // Business logic
        if (temperature > 40)
        {
            Console.WriteLine(
                "ALERT: High temperature detected!");
        }
        else
        {
            Console.WriteLine(
                "Status: Normal");
        }

        // Save processing progress
        await args.UpdateCheckpointAsync(
            args.CancellationToken
        );

        Console.WriteLine("Checkpoint updated.");

        Console.WriteLine(
            "--------------------------------");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Event processing failed: {ex.Message}");

        // No checkpoint is written for this failed event.
        // Stop the demo rather than silently skip it.
        throw;
    }
}

// Error processing handler
static Task ProcessErrorHandler(
    ProcessErrorEventArgs args)
{
    Console.WriteLine(
        $"Partition: {args.PartitionId}");

    Console.WriteLine(
        $"Operation: {args.Operation}");

    Console.WriteLine(
        $"Error: {args.Exception.Message}");

    return Task.CompletedTask;
}