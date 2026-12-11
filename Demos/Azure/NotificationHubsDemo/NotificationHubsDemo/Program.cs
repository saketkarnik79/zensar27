using Microsoft.Azure.NotificationHubs;

string connectionString = "Endpoint=sb://skzen27demonhns.servicebus.windows.net/;SharedAccessKeyName=DefaultFullSharedAccessSignature;SharedAccessKey=KmOlWjc94J06g+PnCtER5Cgro6no6Ed2/Vd/WoaqIXw=";

string hubName = "order-notification-hub";

NotificationHubClient hub =
    NotificationHubClient.CreateClientFromConnectionString(
        connectionString,
        hubName);

Console.WriteLine("Azure Notification Hubs Lab");
Console.WriteLine("===========================");

while (true)
{
    Console.WriteLine("\n1. Test Connectivity");
    Console.WriteLine("2. Create Device Installations");
    Console.WriteLine("3. Get Device Installations");
    Console.WriteLine("4. Update Device Tags");
    Console.WriteLine("5. Prepare Broadcast Notification");
    Console.WriteLine("6. Prepare Targeted Notification");
    Console.WriteLine("7. Attempt Azure Notification Send");
    Console.WriteLine("8. Delete Device Installations");
    Console.WriteLine("0. Exit");

    Console.Write("\nEnter your choice: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                await TestConnectivity();
                break;

            case "2":
                await CreateInstallations();
                break;

            case "3":
                await GetInstallations();
                break;

            case "4":
                await UpdateInstallation();
                break;

            case "5":
                PrepareBroadcastNotification();
                break;

            case "6":
                await PrepareTargetedNotification();
                break;

            case "7":
                await SendNotification();
                break;

            case "8":
                await DeleteInstallations();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Operation failed: {ex.Message}");
    }
}
Console.ReadKey();

// -----------------------------------------
// 1. Test connectivity
// -----------------------------------------

async Task TestConnectivity()
{
    string registrationId =
        await hub.CreateRegistrationIdAsync();

    Console.WriteLine(
        "Successfully communicated with Azure.");

    Console.WriteLine(
        $"Generated Registration ID: {registrationId}");
}

// -----------------------------------------
// 2. Create device installations
// -----------------------------------------

async Task CreateInstallations()
{
    Installation device1 = new Installation
    {
        InstallationId = "device-001",

        Platform = NotificationPlatform.Wns,

        PushChannel =
            "https://demo.notify.windows.com/?token=device001",

        Tags = new List<string>
        {
            "premium",
            "india",
            "orders"
        }
    };

    Installation device2 = new Installation
    {
        InstallationId = "device-002",

        Platform = NotificationPlatform.Wns,

        PushChannel =
            "https://demo.notify.windows.com/?token=device002",

        Tags = new List<string>
        {
            "standard",
            "india",
            "offers"
        }
    };

    await hub.CreateOrUpdateInstallationAsync(device1);

    Console.WriteLine(
        "Creation requested for device-001.");

    await hub.CreateOrUpdateInstallationAsync(device2);

    Console.WriteLine(
        "Creation requested for device-002.");
}

// -----------------------------------------
// 3. Retrieve device installations
// -----------------------------------------

async Task GetInstallations()
{
    foreach (string id in new[]
    {
        "device-001",
        "device-002"
    })
    {
        Installation installation =
            await hub.GetInstallationAsync(id);

        Console.WriteLine("\nDevice Details");
        Console.WriteLine("----------------");

        Console.WriteLine(
            $"Installation ID: {installation.InstallationId}");

        Console.WriteLine(
            $"Platform: {installation.Platform}");

        Console.WriteLine(
            $"Push Channel: {installation.PushChannel}");

        Console.WriteLine(
            $"Tags: {string.Join(", ", installation.Tags)}");
    }
}

// -----------------------------------------
// 4. Update device tags
// -----------------------------------------

async Task UpdateInstallation()
{
    Installation installation =
        await hub.GetInstallationAsync("device-002");

    installation.Tags = new List<string>
    {
        "premium",
        "india",
        "orders",
        "offers"
    };

    await hub.CreateOrUpdateInstallationAsync(
        installation);

    Console.WriteLine(
        "Tag update requested for device-002.");

    Console.WriteLine(
        "Device upgraded from standard to premium.");
}

// -----------------------------------------
// 5. Prepare broadcast notification
// -----------------------------------------

void PrepareBroadcastNotification()
{
    string payload = """
        <toast>
            <visual>
                <binding template="ToastGeneric">
                    <text>Order Management System</text>
                    <text>Welcome to our notification service.</text>
                </binding>
            </visual>
        </toast>
        """;

    Console.WriteLine("\nBroadcast Notification");
    Console.WriteLine("----------------------");

    Console.WriteLine("Target: All registered WNS devices");

    Console.WriteLine(payload);

    Console.WriteLine(
        "Simulation only. Notification not sent.");
}

// -----------------------------------------
// 6. Prepare targeted notification
// -----------------------------------------

async Task PrepareTargetedNotification()
{
    Console.Write("Enter target tag: ");

    string tag = Console.ReadLine() ?? "premium";

    string payload = """
        <toast>
            <visual>
                <binding template="ToastGeneric">
                    <text>Order Update</text>
                    <text>Your order has been shipped.</text>
                </binding>
            </visual>
        </toast>
        """;

    Console.WriteLine($"\nTarget Tag: {tag}");

    Console.WriteLine(payload);

    Console.WriteLine("\nMatching demo installations:");

    foreach (string id in new[]
    {
        "device-001",
        "device-002"
    })
    {
        Installation installation =
            await hub.GetInstallationAsync(id);

        if (installation.Tags.Contains(tag))
        {
            Console.WriteLine(
                installation.InstallationId);
        }
    }

    Console.WriteLine(
        "Local targeting simulation completed.");
}

// -----------------------------------------
// 7. Attempt sending a notification
// -----------------------------------------

async Task SendNotification()
{
    string payload = """
        <toast>
            <visual>
                <binding template="ToastGeneric">
                    <text>Order Shipped</text>
                    <text>Your order is on its way.</text>
                </binding>
            </visual>
        </toast>
        """;

    Console.WriteLine(
        "Attempting to send notification to Azure...");

    try
    {
        NotificationOutcome outcome =
            await hub.SendWindowsNativeNotificationAsync(
                payload,
                "premium");

        Console.WriteLine(
            $"Notification State: {outcome.State}");

        Console.WriteLine(
            $"Notification ID: {outcome.NotificationId}");

        Console.WriteLine(
            "Request processed. Delivery is not confirmed.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Send operation failed: {ex.Message}");

        Console.WriteLine(
            "WNS credentials are not configured.");

        Console.WriteLine(
            "Actual push delivery is outside this lab.");
    }
}

// -----------------------------------------
// 8. Delete device installations
// -----------------------------------------

async Task DeleteInstallations()
{
    await hub.DeleteInstallationAsync("device-001");

    Console.WriteLine(
        "Deletion requested for device-001.");

    await hub.DeleteInstallationAsync("device-002");

    Console.WriteLine(
        "Deletion requested for device-002.");
}