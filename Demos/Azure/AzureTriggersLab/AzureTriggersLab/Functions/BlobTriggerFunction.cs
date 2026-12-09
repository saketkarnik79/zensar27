//using Microsoft.Azure.Functions.Worker;
//using Microsoft.Extensions.Logging;

//namespace AzureTriggersLab.Functions;

//public class BlobTriggerFunction
//{
//    private readonly ILogger<BlobTriggerFunction> _logger;

//    public BlobTriggerFunction(
//        ILogger<BlobTriggerFunction> logger)
//    {
//        _logger = logger;
//    }

//    [Function("BlobTriggerFunction")]
//    public async Task Run(
//        [BlobTrigger(
//            "uploads/{name}",
//            Connection = "BlobStorageConnection")]
//        Stream blobStream,
//        string name)
//    {
//        _logger.LogInformation(
//            "Blob Trigger executed.");

//        _logger.LogInformation(
//            "File Name: {FileName}", name);

//        using StreamReader reader =
//            new StreamReader(blobStream);

//        string content =
//            await reader.ReadToEndAsync();

//        _logger.LogInformation(
//            "File Content: {Content}", content);

//        _logger.LogInformation(
//            "Blob processing completed successfully.");
//    }
//}


using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text.Json;

namespace AzureTriggersLab.Functions;

public class BlobTriggerFunction
{
    private readonly ILogger<BlobTriggerFunction> _logger;

    public BlobTriggerFunction(
        ILogger<BlobTriggerFunction> logger)
    {
        _logger = logger;
    }

    [Function("BlobTriggerFunction")]
    [BlobOutput(
        "processed/{name}.json",
        Connection = "BlobStorageConnection")]
    public async Task<string?> Run(
        [BlobTrigger(
            "uploads/{name}",
            Connection = "BlobStorageConnection")]
        string blobContent,
        string name)
    {
        if (!name.EndsWith(
            ".csv",
            StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation(
                "Skipping non-CSV file: {Name}", name);

            return null;
        }

        _logger.LogInformation(
            "Processing sales file: {Name}", name);

        using StringReader reader =
            new StringReader(blobContent);

        // Skip CSV header
        await reader.ReadLineAsync();

        int totalOrders = 0;
        int totalQuantity = 0;
        int invalidRows = 0;
        decimal totalRevenue = 0;

        string? line;

        while ((line = await reader.ReadLineAsync())
            != null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] columns = line.Split(',');

            if (columns.Length != 4 ||
                !int.TryParse(
                    columns[2], out int quantity) ||
                !decimal.TryParse(
                    columns[3],
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal price) ||
                quantity < 0 ||
                price < 0)
            {
                invalidRows++;

                _logger.LogWarning(
                    "Invalid CSV row: {Row}", line);

                continue;
            }

            decimal revenue = quantity * price;

            totalOrders++;
            totalQuantity += quantity;
            totalRevenue += revenue;

            _logger.LogInformation(
                "Order: {OrderId}, Product: {Product}, " +
                "Revenue: {Revenue}",
                columns[0],
                columns[1],
                revenue);
        }

        var report = new
        {
            FileName = name,
            ProcessedAt = DateTime.UtcNow,
            TotalOrders = totalOrders,
            TotalQuantity = totalQuantity,
            TotalRevenue = totalRevenue,
            InvalidRows = invalidRows,
            Status = invalidRows == 0
                ? "Processed"
                : "ProcessedWithWarnings"
        };

        _logger.LogInformation(
            "Total Orders: {Orders}", totalOrders);

        _logger.LogInformation(
            "Total Quantity: {Quantity}", totalQuantity);

        _logger.LogInformation(
            "Total Revenue: {Revenue}", totalRevenue);

        _logger.LogInformation(
            "Blob processing completed successfully.");

        return JsonSerializer.Serialize(
            report,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
    }
}