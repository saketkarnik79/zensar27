//using Azure.Storage.Blobs;
//using Azure.Storage.Blobs.Models;

//namespace DemoBlobStorage
//{
//    internal class Program
//    {
//        static async Task Main(string[] args)
//        {
//            string connectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=u/1ycccX89At2RB9rOwm/JbuTz6JL1sDxntIz3HRpACF2XUk7XKaka8HHyYc/sxLxx6EqoFPojff+AStS8QeRg==;EndpointSuffix=core.windows.net";

//            BlobServiceClient serviceClient =
//                new BlobServiceClient(connectionString);

//            Console.WriteLine("Connected to Azure Blob Storage");
//            Console.WriteLine($"Account: {serviceClient.AccountName}");
//            Console.WriteLine($"Endpoint: {serviceClient.Uri}");

//            // Create containers
//            string[] containers =
//            {
//                "documents",
//                "images",
//                "logs",
//                "backups"
//            };

//            foreach (string name in containers)
//            {
//                BlobContainerClient containerClient =
//                    serviceClient.GetBlobContainerClient(name);

//                await containerClient.CreateIfNotExistsAsync(
//                    PublicAccessType.None);

//                Console.WriteLine($"Container available: {name}");
//            }

//            // List containers
//            Console.WriteLine("\nAvailable Containers:");

//            await foreach (BlobContainerItem container
//                in serviceClient.GetBlobContainersAsync())
//            {
//                Console.WriteLine(
//                    $"{container.Name} | " +
//                    $"{container.Properties.LastModified}");
//            }

//            // Check container existence
//            BlobContainerClient documentsContainer =
//                serviceClient.GetBlobContainerClient("documents");

//            bool exists = await documentsContainer.ExistsAsync();

//            Console.WriteLine($"\nDocuments container exists: {exists}");

//            // Get container properties
//            var properties =
//                await documentsContainer.GetPropertiesAsync();

//            Console.WriteLine(
//                $"Last Modified: {properties.Value.LastModified}");

//            Console.WriteLine(
//                $"Public Access: {properties.Value.PublicAccess}");

//            Console.ReadKey();
//        }
//    }
//}

//Demo 2
//using Azure.Storage.Blobs;
//using Azure.Storage.Blobs.Specialized;
//using System.Text;

//string connectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=u/1ycccX89At2RB9rOwm/JbuTz6JL1sDxntIz3HRpACF2XUk7XKaka8HHyYc/sxLxx6EqoFPojff+AStS8QeRg==;EndpointSuffix=core.windows.net";

//BlobServiceClient serviceClient =
//    new(connectionString);

//BlobContainerClient container =
//    serviceClient.GetBlobContainerClient("blob-types");

//await container.CreateIfNotExistsAsync();

//// ==========================================
//// 1. BLOCK BLOB
//// ==========================================

//BlockBlobClient blockBlob =
//    container.GetBlockBlobClient("sales-report.txt");

//string report = """
//    Monthly Sales Report
//    --------------------
//    Total Orders: 1500
//    Total Revenue: 750000
//    """;

//using (MemoryStream stream =
//    new(Encoding.UTF8.GetBytes(report)))
//{
//    await blockBlob.UploadAsync(stream);
//}

//Console.WriteLine("Block blob uploaded.");

//// ==========================================
//// 2. APPEND BLOB
//// ==========================================

//AppendBlobClient appendBlob =
//    container.GetAppendBlobClient("application.log");

//await appendBlob.CreateIfNotExistsAsync();

//for (int i = 1; i <= 5; i++)
//{
//    string log =
//        $"{DateTime.UtcNow:O} - Log entry {i}\n";

//    using MemoryStream stream =
//        new(Encoding.UTF8.GetBytes(log));

//    await appendBlob.AppendBlockAsync(stream);
//}

//Console.WriteLine("Append blob created and updated.");

//var logContent =
//    await appendBlob.DownloadContentAsync();

//Console.WriteLine(logContent.Value.Content.ToString());

//// ==========================================
//// 3. PAGE BLOB
//// ==========================================

//PageBlobClient pageBlob =
//    container.GetPageBlobClient("virtual-disk.bin");

//if (!await pageBlob.ExistsAsync())
//{
//    // Create a 4 KB page blob
//    await pageBlob.CreateAsync(4096);
//}

//// Page data must be aligned to 512 bytes
//byte[] pageData = new byte[512];

//byte[] message =
//    Encoding.UTF8.GetBytes("Azure Page Blob Demo");

//Array.Copy(message, pageData, message.Length);

//using (MemoryStream stream = new(pageData))
//{
//    // Write to the second 512-byte page
//    await pageBlob.UploadPagesAsync(stream, 512);
//}

//Console.WriteLine("Page blob created and updated.");

//// List all blobs with their types
//await foreach (var blob in container.GetBlobsAsync())
//{
//    Console.WriteLine(
//        $"{blob.Name} | {blob.Properties.BlobType}");
//}
//Console.ReadKey();

//Demo 3
//using Azure.Storage.Blobs;
//using Azure.Storage.Blobs.Models;

//string connectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=u/1ycccX89At2RB9rOwm/JbuTz6JL1sDxntIz3HRpACF2XUk7XKaka8HHyYc/sxLxx6EqoFPojff+AStS8QeRg==;EndpointSuffix=core.windows.net";

//BlobServiceClient serviceClient =
//    new(connectionString);

//BlobContainerClient container =
//    serviceClient.GetBlobContainerClient("documents");

//await container.CreateIfNotExistsAsync();

//Directory.CreateDirectory("uploads");
//Directory.CreateDirectory("downloads");

//string localFile = "uploads/employees.csv";
//string blobName = "employees.csv";

//await File.WriteAllTextAsync(localFile, """
//    EmployeeId,Name,Department,Salary
//    101,Amit,IT,75000
//    102,Priya,HR,65000
//    103,Rahul,Finance,80000
//    """);

//BlobClient blob = container.GetBlobClient(blobName);

//// ==========================================
//// 1. UPLOAD FILE
//// ==========================================

//await blob.UploadAsync(localFile, overwrite: true);

//Console.WriteLine("File uploaded successfully.");
//Console.WriteLine($"Blob URL: {blob.Uri}");

//// ==========================================
//// 2. CHECK EXISTENCE
//// ==========================================

//bool exists = await blob.ExistsAsync();

//Console.WriteLine($"Blob exists: {exists}");

//// ==========================================
//// 3. LIST BLOBS
//// ==========================================

//Console.WriteLine("\nAvailable Blobs:");

//await foreach (BlobItem item in container.GetBlobsAsync())
//{
//    Console.WriteLine(
//        $"{item.Name} | " +
//        $"{item.Properties.ContentLength} bytes");
//}

//// ==========================================
//// 4. DOWNLOAD FILE
//// ==========================================

//string downloadPath = "downloads/employees.csv";

//await blob.DownloadToAsync(downloadPath);

//Console.WriteLine($"Downloaded to: {downloadPath}");

//// ==========================================
//// 5. READ BLOB CONTENT
//// ==========================================

//var content = await blob.DownloadContentAsync();

//Console.WriteLine("\nBlob Content:");
//Console.WriteLine(content.Value.Content.ToString());

//// ==========================================
//// 6. UPDATE BLOB
//// ==========================================

//await File.AppendAllTextAsync(
//    localFile,
//    "\n104,Neha,Marketing,70000");

//await blob.UploadAsync(localFile, overwrite: true);

//Console.WriteLine("Blob updated successfully.");

//// ==========================================
//// 7. COPY BLOB
//// ==========================================

//BlobClient backupBlob =
//    container.GetBlobClient("backup/employees.csv");

//// Generate a short-lived read-only SAS
//var sourceUri = blob.GenerateSasUri(
//    Azure.Storage.Sas.BlobSasPermissions.Read,
//    DateTimeOffset.UtcNow.AddMinutes(15));

//var copyOperation =
//    await backupBlob.StartCopyFromUriAsync(sourceUri);

//await copyOperation.WaitForCompletionAsync();

//Console.WriteLine("Blob copied successfully.");

//// ==========================================
//// 8. DELETE BLOB
//// ==========================================

//BlobClient temporaryBlob =
//    container.GetBlobClient("temporary.txt");

//await temporaryBlob.UploadAsync(
//    BinaryData.FromString("Temporary data"),
//    overwrite: true);

//await temporaryBlob.DeleteIfExistsAsync(
//    DeleteSnapshotsOption.IncludeSnapshots);

//Console.WriteLine("Temporary blob deleted.");
//Console.ReadKey();

//Demo 4
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

string connectionString = "DefaultEndpointsProtocol=https;AccountName=skzen27demostorage;AccountKey=u/1ycccX89At2RB9rOwm/JbuTz6JL1sDxntIz3HRpACF2XUk7XKaka8HHyYc/sxLxx6EqoFPojff+AStS8QeRg==;EndpointSuffix=core.windows.net";

BlobServiceClient serviceClient =
    new(connectionString);

BlobContainerClient container =
    serviceClient.GetBlobContainerClient("tier-demo");

await container.CreateIfNotExistsAsync();

// ==========================================
// UPLOAD BLOBS WITH DIFFERENT ACCESS TIERS
// ==========================================

var files = new[]
{
    (Name: "current-sales.txt", Tier: AccessTier.Hot),
    (Name: "previous-sales.txt", Tier: AccessTier.Cool),
    (Name: "historical-sales.txt", Tier: AccessTier.Cold),
    (Name: "old-records.txt", Tier: AccessTier.Archive)
};

foreach (var file in files)
{
    BlobClient blob = container.GetBlobClient(file.Name);

    if (!await blob.ExistsAsync())
    {
        await blob.UploadAsync(
            BinaryData.FromString(
                $"Sample data for {file.Name}"),
            new BlobUploadOptions
            {
                AccessTier = file.Tier
            });
    }

    Console.WriteLine(
        $"{file.Name} uploaded or already exists.");
}

// ==========================================
// DISPLAY CURRENT ACCESS TIERS
// ==========================================

await foreach (var item in container.GetBlobsAsync())
{
    Console.WriteLine(
        $"{item.Name} | {item.Properties.AccessTier}");
}

// ==========================================
// CHANGE HOT TO COOL
// ==========================================

BlobClient currentSales =
    container.GetBlobClient("current-sales.txt");

await currentSales.SetAccessTierAsync(AccessTier.Cool);

Console.WriteLine("Current sales moved to Cool tier.");

// ==========================================
// REQUEST ARCHIVE REHYDRATION
// ==========================================

BlobClient archivedBlob =
    container.GetBlobClient("old-records.txt");

var archiveProperties =
    (await archivedBlob.GetPropertiesAsync()).Value;

if (archiveProperties.AccessTier == AccessTier.Archive
    && archiveProperties.ArchiveStatus == null)
{
    await archivedBlob.SetAccessTierAsync(
        AccessTier.Hot, rehydratePriority: RehydratePriority.Standard);

    Console.WriteLine("Archive rehydration requested.");
}

// ==========================================
// CHECK REHYDRATION STATUS
// ==========================================

var properties =
    (await archivedBlob.GetPropertiesAsync()).Value;

Console.WriteLine($"Tier: {properties.AccessTier}");
Console.WriteLine($"Archive Status: {properties.ArchiveStatus}");

Console.ReadKey();