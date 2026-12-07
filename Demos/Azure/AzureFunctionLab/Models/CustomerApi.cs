using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace AzureFunctionsLab.Functions;

public class CustomerApi
{
    private readonly ILogger<CustomerApi> _logger;

    public CustomerApi(ILogger<CustomerApi> logger)
    {
        _logger = logger;
    }

    [Function("GetCustomers")]
    public async Task<HttpResponseData> GetCustomers(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "get",
            Route = "customers")]
        HttpRequestData req)
    {
        _logger.LogInformation("Retrieving customers");

        var customers = new[]
        {
            new { Id = 1, Name = "Amit Shah" },
            new { Id = 2, Name = "Neha Patel" },
            new { Id = 3, Name = "Rahul Sharma" }
        };

        var response = req.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(customers);

        return response;
    }

    [Function("CreateCustomer")]
    public async Task<HttpResponseData> CreateCustomer(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "customers")]
        HttpRequestData req)
    {
        var customer = await req.ReadFromJsonAsync<Customer>();

        if (customer == null ||
            string.IsNullOrWhiteSpace(customer.Name))
        {
            var error = req.CreateResponse(
                HttpStatusCode.BadRequest);

            await error.WriteStringAsync(
                "Customer name is required.");

            return error;
        }

        _logger.LogInformation(
            "Customer received: {Name}", customer.Name);

        var response = req.CreateResponse(HttpStatusCode.Created);

        await response.WriteAsJsonAsync(new
        {
            Id = Guid.NewGuid(),
            customer.Name,
            customer.Email,
            Message = "Customer received successfully"
        });

        return response;
    }
}

public class Customer
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}