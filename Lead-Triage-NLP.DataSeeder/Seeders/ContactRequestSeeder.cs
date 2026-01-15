using Lead_Triage_NLP.DataSeeder.Models;
using Microsoft.Azure.Cosmos;
using System.Text.Json;

namespace Lead_Triage_NLP.DataSeeder.Seeders;

public class ContactRequestSeeder
{
    private readonly CosmosClient _cosmosClient;
    private readonly string _databaseName;
    private readonly string _containerName;
    private readonly string _partitionKeyPath;
    private readonly string _dataFilePath;

    public ContactRequestSeeder(
        CosmosClient cosmosClient,
        string databaseName,
        string containerName,
        string partitionKeyPath,
        string dataFilePath)
    {
        _cosmosClient = cosmosClient;
        _databaseName = databaseName;
        _containerName = containerName;
        _partitionKeyPath = partitionKeyPath;
        _dataFilePath = dataFilePath;
    }

    public async Task<SeederResult> SeedAsync()
    {
        Console.WriteLine("=== Contact Request Seeder ===");
        Console.WriteLine($"Database: {_databaseName}");
        Console.WriteLine($"Container: {_containerName}");
        Console.WriteLine($"Data File: {_dataFilePath}");
        Console.WriteLine();

        // Get or create database
        var database = await _cosmosClient.CreateDatabaseIfNotExistsAsync(_databaseName);
        Console.WriteLine($"✓ Database '{_databaseName}' ready");

        // Get or create container
        var containerResponse = await database.Database.CreateContainerIfNotExistsAsync(
            new ContainerProperties
            {
                Id = _containerName,
                PartitionKeyPath = _partitionKeyPath
            }
            // No throughput specified - serverless mode doesn't support it
        );
        var container = containerResponse.Container;
        Console.WriteLine($"✓ Container '{_containerName}' ready");
        Console.WriteLine();

        // Read JSON file
        if (!File.Exists(_dataFilePath))
        {
            throw new FileNotFoundException($"Data file not found: {_dataFilePath}");
        }

        var jsonContent = await File.ReadAllTextAsync(_dataFilePath);
        var jsonDocument = JsonDocument.Parse(jsonContent);
        var messages = jsonDocument.RootElement.GetProperty("messages");

        Console.WriteLine($"Found {messages.GetArrayLength()} contact requests to upload");
        Console.WriteLine("Starting upload...");
        Console.WriteLine();

        int successCount = 0;
        int errorCount = 0;
        int skippedCount = 0;

        foreach (var message in messages.EnumerateArray())
        {
            try
            {
                var id = message.GetProperty("id").GetString();

                // Create a proper document with lowercase property names for Cosmos DB
                var document = new
                {
                    id = id,
                    email = message.GetProperty("email").GetString(),
                    phoneNumber = message.GetProperty("phoneNumber").GetString(),
                    message = message.GetProperty("message").GetString(),
                    dateCreated = message.GetProperty("dateCreated").GetString()
                    // terms = new List<object>(), // Empty for now
                    // sentiment = 0, // Neutral
                    // intentScore = 0.0
                };

                // Upload to Cosmos DB
                await container.CreateItemAsync(document, new PartitionKey(id));
                successCount++;
                Console.WriteLine($"\r✓ Uploaded: {successCount}/{messages.GetArrayLength()} | Skipped: {skippedCount} | Errors: {errorCount}");
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                // Item already exists, skip it
                skippedCount++;
                Console.WriteLine($"\r✓ Uploaded: {successCount}/{messages.GetArrayLength()} | Skipped: {skippedCount} | Errors: {errorCount}");
            }
            catch (Exception ex)
            {
                errorCount++;
                Console.WriteLine();
                Console.WriteLine($"✗ Error uploading item: {ex.Message}");
            }
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("=== Upload Complete ===");
        Console.WriteLine($"Successfully uploaded: {successCount}");
        Console.WriteLine($"Skipped (already exist): {skippedCount}");
        Console.WriteLine($"Errors: {errorCount}");
        Console.WriteLine($"Total items: {messages.GetArrayLength()}");

        return new SeederResult
        {
            TotalItems = messages.GetArrayLength(),
            SuccessCount = successCount,
            SkippedCount = skippedCount,
            ErrorCount = errorCount
        };
    }
}
