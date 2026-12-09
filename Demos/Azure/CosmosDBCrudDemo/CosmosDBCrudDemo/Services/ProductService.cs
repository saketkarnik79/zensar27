using Microsoft.Azure.Cosmos;
using CosmosDBCrudDemo.Models;

namespace CosmosDBCrudDemo.Services;

public class ProductService
{
    private readonly Container _container;

    public ProductService(Container container)
    {
        _container = container;
    }

    // CREATE
    public async Task CreateProductAsync(Product product)
    {
        ItemResponse<Product> response =
            await _container.CreateItemAsync(
                product,
                new PartitionKey(product.Category));

        Console.WriteLine("Product created successfully.");
        Console.WriteLine($"Status: {response.StatusCode}");
        Console.WriteLine($"Request Charge: {response.RequestCharge} RU");
    }

    // READ
    public async Task<Product> GetProductAsync(
        string id, string category)
    {
        ItemResponse<Product> response =
            await _container.ReadItemAsync<Product>(
                id,
                new PartitionKey(category));

        Console.WriteLine($"Request Charge: {response.RequestCharge} RU");

        return response.Resource;
    }

    // READ ALL
    public async Task<List<Product>> GetAllProductsAsync()
    {
        var products = new List<Product>();

        QueryDefinition query =
            new QueryDefinition("SELECT * FROM c");

        using FeedIterator<Product> iterator =
            _container.GetItemQueryIterator<Product>(query);

        double totalRU = 0;

        while (iterator.HasMoreResults)
        {
            FeedResponse<Product> response =
                await iterator.ReadNextAsync();

            products.AddRange(response);
            totalRU += response.RequestCharge;
        }

        Console.WriteLine($"Total Request Charge: {totalRU} RU");

        return products;
    }

    // UPDATE
    public async Task UpdateProductAsync(Product product)
    {
        ItemResponse<Product> response =
            await _container.ReplaceItemAsync(
                product,
                product.Id,
                new PartitionKey(product.Category));

        Console.WriteLine("Product updated successfully.");
        Console.WriteLine($"Status: {response.StatusCode}");
        Console.WriteLine($"Request Charge: {response.RequestCharge} RU");
    }

    // DELETE
    public async Task DeleteProductAsync(
        string id, string category)
    {
        ItemResponse<Product> response =
            await _container.DeleteItemAsync<Product>(
                id,
                new PartitionKey(category));

        Console.WriteLine("Product deleted successfully.");
        Console.WriteLine($"Status: {response.StatusCode}");
        Console.WriteLine($"Request Charge: {response.RequestCharge} RU");
    }

        public async Task<List<Product>> GetProductsByCategoryAsync(
        string category)
    {
        var products = new List<Product>();

        QueryDefinition query =
            new QueryDefinition(
                "SELECT * FROM c WHERE c.category = @category")
            .WithParameter("@category", category);

        QueryRequestOptions options = new QueryRequestOptions
        {
            PartitionKey = new PartitionKey(category)
        };

        using FeedIterator<Product> iterator =
            _container.GetItemQueryIterator<Product>(
                query,
                requestOptions: options);

        while (iterator.HasMoreResults)
        {
            FeedResponse<Product> response =
                await iterator.ReadNextAsync();

            products.AddRange(response);

            Console.WriteLine(
                $"Request Charge: {response.RequestCharge} RU");
        }

        return products;
    }

}
