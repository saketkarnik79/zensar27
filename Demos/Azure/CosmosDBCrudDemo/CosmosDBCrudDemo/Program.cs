using Microsoft.Azure.Cosmos;
using CosmosDBCrudDemo.Models;
using CosmosDBCrudDemo.Services;
using System.Net;

// Read connection string
string connectionString = "AccountEndpoint=https://skzen27democosmos.documents.azure.com:443/;AccountKey=uRhGWiVBofThecje2DseD7WOCUsZxUCrqGcypJvzPpyTbCtJA399DrSeEgqDg21xffJt4iFLQuGHACDbACy6XA==;";

string databaseId = "RetailDB";
string containerId = "Products";

// Initialize Cosmos DB client
using CosmosClient cosmosClient =
    new CosmosClient(connectionString);

// Create database if it does not exist
Database database =
    await cosmosClient.CreateDatabaseIfNotExistsAsync(
        databaseId);

// Create container if it does not exist
Container container =
    await database.CreateContainerIfNotExistsAsync(
        containerId,
        "/category");

// Initialize service
ProductService service = new ProductService(container);

Console.WriteLine("Connected to Azure Cosmos DB.");

while (true)
{
    Console.WriteLine("\n================================");
    Console.WriteLine("   PRODUCT MANAGEMENT SYSTEM");
    Console.WriteLine("================================");
    Console.WriteLine("1. Create Product");
    Console.WriteLine("2. Read Product");
    Console.WriteLine("3. Read All Products");
    Console.WriteLine("4. Update Product");
    Console.WriteLine("5. Delete Product");
    Console.WriteLine("6. Exit");
    Console.WriteLine("7. Search Products by Category");
    Console.Write("Enter your choice: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                {
                    Product product = new Product();

                    Console.Write("Enter Product ID: ");
                    product.Id = Console.ReadLine()!;

                    Console.Write("Enter Product Name: ");
                    product.Name = Console.ReadLine()!;

                    Console.Write("Enter Category: ");
                    product.Category = Console.ReadLine()!;

                    Console.Write("Enter Price: ");
                    product.Price =
                        decimal.Parse(Console.ReadLine()!);

                    Console.Write("Enter Quantity: ");
                    product.Quantity =
                        int.Parse(Console.ReadLine()!);

                    await service.CreateProductAsync(product);

                    break;
                }

            case "2":
                {
                    Console.Write("Enter Product ID: ");
                    string id = Console.ReadLine()!;

                    Console.Write("Enter Category: ");
                    string category = Console.ReadLine()!;

                    Product product =
                        await service.GetProductAsync(id, category);

                    DisplayProduct(product);

                    break;
                }

            case "3":
                {
                    List<Product> products =
                        await service.GetAllProductsAsync();

                    Console.WriteLine(
                        $"\nTotal Products: {products.Count}");

                    foreach (Product product in products)
                    {
                        DisplayProduct(product);
                    }

                    break;
                }

            case "4":
                {
                    Console.Write("Enter Product ID: ");
                    string id = Console.ReadLine()!;

                    Console.Write("Enter Category: ");
                    string category = Console.ReadLine()!;

                    Product product =
                        await service.GetProductAsync(id, category);

                    Console.WriteLine("\nExisting Product:");
                    DisplayProduct(product);

                    Console.Write("Enter New Name: ");
                    product.Name = Console.ReadLine()!;

                    Console.Write("Enter New Price: ");
                    product.Price =
                        decimal.Parse(Console.ReadLine()!);

                    Console.Write("Enter New Quantity: ");
                    product.Quantity =
                        int.Parse(Console.ReadLine()!);

                    await service.UpdateProductAsync(product);

                    break;
                }

            case "5":
                {
                    Console.Write("Enter Product ID: ");
                    string id = Console.ReadLine()!;

                    Console.Write("Enter Category: ");
                    string category = Console.ReadLine()!;

                    Console.Write("Confirm deletion (y/n): ");

                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        await service.DeleteProductAsync(
                            id, category);
                    }

                    break;
                }

            case "6":
                Console.WriteLine("Application closed.");
                return;
            case "7":
                {
                    Console.Write("Enter Category: ");
                    string category = Console.ReadLine()!;

                    var products =
                        await service.GetProductsByCategoryAsync(category);

                    foreach (var product in products)
                    {
                        DisplayProduct(product);
                    }

                    break;
                }

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (CosmosException ex)
        when (ex.StatusCode == HttpStatusCode.NotFound)
    {
        Console.WriteLine("Product not found.");
    }
    catch (CosmosException ex)
        when (ex.StatusCode == HttpStatusCode.Conflict)
    {
        Console.WriteLine("Product already exists.");
    }
    catch (CosmosException ex)
    {
        Console.WriteLine(
            $"Cosmos DB Error: {ex.StatusCode}");

        Console.WriteLine(ex.Message);
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a valid numeric value.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void DisplayProduct(Product product)
{
    Console.WriteLine("------------------------------");
    Console.WriteLine($"ID       : {product.Id}");
    Console.WriteLine($"Name     : {product.Name}");
    Console.WriteLine($"Category : {product.Category}");
    Console.WriteLine($"Price    : {product.Price:F2}");
    Console.WriteLine($"Quantity : {product.Quantity}");
    Console.WriteLine("------------------------------");
}
