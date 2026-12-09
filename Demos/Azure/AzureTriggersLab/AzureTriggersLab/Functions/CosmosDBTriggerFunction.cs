
//using Microsoft.Azure.Functions.Worker;
//using Microsoft.Extensions.Logging;
//using AzureTriggersLab.Models;

//namespace AzureTriggersLab.Functions;

//public class CosmosDBTriggerFunction
//{
//    private readonly ILogger<CosmosDBTriggerFunction> _logger;

//    public CosmosDBTriggerFunction(
//        ILogger<CosmosDBTriggerFunction> logger)
//    {
//        _logger = logger;
//    }

//    [Function("CosmosDBTriggerFunction")]
//    public void Run(
//        [CosmosDBTrigger(
//            databaseName: "RetailDB",
//            containerName: "Products",
//            Connection = "CosmosDBConnection",
//            LeaseContainerName = "leases",
//            CreateLeaseContainerIfNotExists = true)]
//        IReadOnlyList<Product> products)
//    {
//        if (products == null || products.Count == 0)
//        {
//            return;
//        }

//        _logger.LogInformation(
//            "Number of changed documents: {Count}",
//            products.Count);

//        foreach (Product product in products)
//        {
//            _logger.LogInformation(
//                "Product ID: {Id}", product.Id);

//            _logger.LogInformation(
//                "Product Name: {Name}", product.Name);

//            _logger.LogInformation(
//                "Category: {Category}", product.Category);

//            _logger.LogInformation(
//                "Price: {Price}", product.Price);

//            _logger.LogInformation(
//                "Quantity: {Quantity}", product.Quantity);
//        }
//    }
//}


using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using AzureTriggersLab.Models;

namespace AzureTriggersLab.Functions;

public class CosmosDBTriggerFunction
{
    private readonly ILogger<CosmosDBTriggerFunction> _logger;

    public CosmosDBTriggerFunction(
        ILogger<CosmosDBTriggerFunction> logger)
    {
        _logger = logger;
    }

    [Function("CosmosDBTriggerFunction")]
    public void Run(
        [CosmosDBTrigger(
            databaseName: "RetailDB",
            containerName: "Products",
            Connection = "CosmosDBConnection",
            LeaseContainerName = "leases",
            CreateLeaseContainerIfNotExists = true,
            MaxItemsPerInvocation = 100)]
        IReadOnlyList<Product> products)
    {
        if (products == null || products.Count == 0)
            return;

        _logger.LogInformation(
            "Processing {Count} changed products.",
            products.Count);

        foreach (Product product in products)
        {
            if (product.Quantity < 0 || product.Price < 0)
            {
                _logger.LogError(
                    "Invalid product data: {Id}",
                    product.Id);

                continue;
            }

            decimal inventoryValue =
                product.Price * product.Quantity;

            _logger.LogInformation(
                "Product: {Id} - {Name}, " +
                "Category: {Category}, " +
                "Quantity: {Quantity}, " +
                "Inventory Value: {Value}",
                product.Id,
                product.Name,
                product.Category,
                product.Quantity,
                inventoryValue);

            if (product.Quantity == 0)
            {
                _logger.LogError(
                    "OUT OF STOCK: {ProductName}",
                    product.Name);
            }
            else if (product.Quantity < 5)
            {
                _logger.LogWarning(
                    "LOW STOCK ALERT: {ProductName}, " +
                    "Remaining Quantity: {Quantity}",
                    product.Name,
                    product.Quantity);
            }
            else
            {
                _logger.LogInformation(
                    "Stock Available: {ProductName}",
                    product.Name);
            }
        }

        _logger.LogInformation(
            "Inventory processing completed.");
    }
}