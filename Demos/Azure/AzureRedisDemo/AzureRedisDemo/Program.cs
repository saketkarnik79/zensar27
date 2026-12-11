
using AzureRedisDemo.Models;
using StackExchange.Redis;
using System.Diagnostics;
using System.Text.Json;

// Read Redis connection string
string connectionString = "skzen27demoredis.centralindia.redis.azure.net:10000,password=ZU9BHmamGw4a3RqNv3IaVS4SP-mtZ43efAZCAPpiRpU=,ssl=True,abortConnect=False";

// Connect to Azure Redis
using ConnectionMultiplexer redis =
    await ConnectionMultiplexer.ConnectAsync(
        connectionString);

IDatabase cache = redis.GetDatabase();

Console.WriteLine("Connected to Azure Redis.");
Console.WriteLine($"Ping: {await cache.PingAsync()}");

// ========================================
// DEMO 1: Store data in Redis
// ========================================

Console.WriteLine("\n--- DEMO 1: Store Data ---");

await cache.StringSetAsync(
    "lab:username", "Azure Developer");

Console.WriteLine("Data stored successfully.");

// ========================================
// DEMO 2: Retrieve data
// ========================================

Console.WriteLine("\n--- DEMO 2: Retrieve Data ---");

RedisValue username =
    await cache.StringGetAsync("lab:username");

Console.WriteLine($"Username: {username}");

// ========================================
// DEMO 3: Update data
// ========================================

Console.WriteLine("\n--- DEMO 3: Update Data ---");

await cache.StringSetAsync(
    "lab:username", "Cloud Developer");

username =
    await cache.StringGetAsync("lab:username");

Console.WriteLine($"Updated Username: {username}");

// ========================================
// DEMO 4: Delete data
// ========================================

Console.WriteLine("\n--- DEMO 4: Delete Data ---");

await cache.KeyDeleteAsync("lab:username");

bool exists =
    await cache.KeyExistsAsync("lab:username");

Console.WriteLine($"Key Exists: {exists}");

// ========================================
// DEMO 5: Data expiration (TTL)
// ========================================

Console.WriteLine("\n--- DEMO 5: Data Expiration ---");

await cache.StringSetAsync(
    "lab:otp",
    "123456",
    TimeSpan.FromSeconds(5));

Console.WriteLine(
    $"OTP: {await cache.StringGetAsync("lab:otp")}");

Console.WriteLine("Waiting for 6 seconds...");

await Task.Delay(6000);

RedisValue otp =
    await cache.StringGetAsync("lab:otp");

Console.WriteLine(
    otp.IsNull ? "OTP expired." : otp.ToString());

// ========================================
// DEMO 6: Cache a complex object
// ========================================

Console.WriteLine("\n--- DEMO 6: Cache Object ---");

Product product = new Product
{
    Id = 101,
    Name = "Laptop",
    Price = 55000,
    Stock = 20
};

// Serialize object to JSON
string json = JsonSerializer.Serialize(product);

// Store JSON in Redis
await cache.StringSetAsync(
    "lab:product:101",
    json,
    TimeSpan.FromMinutes(5));

// Retrieve JSON from Redis
RedisValue cachedJson =
    await cache.StringGetAsync("lab:product:101");

// Deserialize JSON into C# object
Product? cachedProduct =
    JsonSerializer.Deserialize<Product>(
        cachedJson.ToString());

Console.WriteLine($"ID: {cachedProduct?.Id}");
Console.WriteLine($"Name: {cachedProduct?.Name}");
Console.WriteLine($"Price: {cachedProduct?.Price}");
Console.WriteLine($"Stock: {cachedProduct?.Stock}");

// ========================================
// DEMO 7: Cache-Aside Pattern
// ========================================

Console.WriteLine("\n--- DEMO 7: Cache-Aside Pattern ---");

// Remove existing key for repeatable testing
await cache.KeyDeleteAsync("lab:product:102");

Stopwatch stopwatch = Stopwatch.StartNew();

// First request: Cache Miss
Product firstProduct =
    await GetProductAsync(102);

stopwatch.Stop();

Console.WriteLine($"Product: {firstProduct.Name}");

Console.WriteLine(
    $"First request: {stopwatch.ElapsedMilliseconds} ms");

// Second request: Cache Hit
stopwatch.Restart();

Product secondProduct =
    await GetProductAsync(102);

stopwatch.Stop();

Console.WriteLine($"Product: {secondProduct.Name}");

Console.WriteLine(
    $"Second request: {stopwatch.ElapsedMilliseconds} ms");

// ========================================
// DEMO 8: Atomic Counter
// ========================================

Console.WriteLine("\n--- DEMO 8: Atomic Counter ---");

await cache.StringSetAsync("lab:visitors", 0);

await cache.StringIncrementAsync("lab:visitors");
await cache.StringIncrementAsync("lab:visitors");
await cache.StringIncrementAsync("lab:visitors");

Console.WriteLine(
    $"Total Visitors: " +
    $"{await cache.StringGetAsync("lab:visitors")}");

await cache.KeyExpireAsync(
    "lab:visitors", TimeSpan.FromMinutes(5));

Console.WriteLine("\nAll Redis demos completed.");
Console.ReadKey();

// ========================================
// Cache-Aside Implementation
// ========================================

async Task<Product> GetProductAsync(int productId)
{
    string key = $"lab:product:{productId}";

    // Step 1: Check Redis
    RedisValue cachedData =
        await cache.StringGetAsync(key);

    // Step 2: Return cached data if available
    if (!cachedData.IsNull)
    {
        Console.WriteLine("CACHE HIT");

        return JsonSerializer.Deserialize<Product>(
            cachedData.ToString())!;
    }

    Console.WriteLine("CACHE MISS");

    // Step 3: Retrieve data from database
    Product dbProduct =
        await GetProductFromDatabaseAsync(productId);

    // Step 4: Store data in Redis
    await cache.StringSetAsync(
        key,
        JsonSerializer.Serialize(dbProduct),
        TimeSpan.FromMinutes(2));

    Console.WriteLine("Product added to Redis.");

    return dbProduct;
}

// ========================================
// Simulated Database
// ========================================

async Task<Product> GetProductFromDatabaseAsync(
    int productId)
{
    Console.WriteLine("Retrieving from database...");

    // Simulate slow database operation
    await Task.Delay(2000);

    return new Product
    {
        Id = productId,
        Name = "Wireless Mouse",
        Price = 1200,
        Stock = 50
    };
}
