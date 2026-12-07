using System.Text.Json;
using AzureFunctionsLab.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzureFunctionsLab.Functions;

public class OrderQueueFunction
{
    private readonly ILogger<OrderQueueFunction> _logger;

    public OrderQueueFunction(
        ILogger<OrderQueueFunction> logger)
    {
        _logger = logger;
    }

    [Function("ProcessOrder")]
    public void Run(
        [QueueTrigger(
            "orders-queue",
            Connection = "AzureWebJobsStorage")]
        string message)
    {
        var order = JsonSerializer.Deserialize<Order>(
            message,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (order == null)
        {
            throw new InvalidOperationException(
                "Invalid order message.");
        }

        _logger.LogInformation(
            "Processing order {OrderId}", order.OrderId);

        _logger.LogInformation(
            "Customer: {Customer}", order.CustomerName);

        _logger.LogInformation(
            "Product: {Product}", order.ProductName);

        _logger.LogInformation(
            "Total Amount: {Amount}", order.TotalAmount);

        _logger.LogInformation(
            "Order {OrderId} processed successfully.",
            order.OrderId);
    }
}