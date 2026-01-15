using Lead_Triage_NLP.DataSeeder.Models;
using Microsoft.Azure.Cosmos;
using System.Text.Json;

namespace Lead_Triage_NLP.DataSeeder.Seeders;

public class CanonicalVocabularySeeder
{
    private readonly CosmosClient _cosmosClient;
    private readonly string _databaseName;
    private readonly string _containerName;
    private readonly string _partitionKeyPath;
    private readonly string _dataFilePath;

    public CanonicalVocabularySeeder(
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
        Console.WriteLine("=== Vocabulary Seeder ===");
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
        var vocabulary = jsonDocument.RootElement.GetProperty("vocabulary");

        Console.WriteLine($"Found {vocabulary.GetArrayLength()} vocabulary terms to upload");
        Console.WriteLine("Starting upload...");
        Console.WriteLine();

        int successCount = 0;
        int errorCount = 0;
        int skippedCount = 0;

        foreach (var vocabularyItem in vocabulary.EnumerateArray())
        {
            try
            {
                var id = vocabularyItem.GetProperty("id").GetString();
                var canonicalTerm = vocabularyItem.GetProperty("canonical_term").GetString();
                var sentiment = vocabularyItem.GetProperty("sentiment").GetString();
                var category = vocabularyItem.GetProperty("category").GetString();

                // Parse surface forms arrays
                var surfaceFormsEn = new List<string>();
                foreach (var form in vocabularyItem.GetProperty("surface_forms_en").EnumerateArray())
                {
                    surfaceFormsEn.Add(form.GetString() ?? string.Empty);
                }

                var surfaceFormsNl = new List<string>();
                foreach (var form in vocabularyItem.GetProperty("surface_forms_nl").EnumerateArray())
                {
                    surfaceFormsNl.Add(form.GetString() ?? string.Empty);
                }

                // Create a proper document for Cosmos DB
                var document = new
                {
                    id = id,
                    canonical_term = canonicalTerm,
                    surface_forms_en = surfaceFormsEn,
                    surface_forms_nl = surfaceFormsNl,
                    sentiment = sentiment,
                    category = category
                };

                // Upload to Cosmos DB
                await container.CreateItemAsync(document, new PartitionKey(id));
                successCount++;
                Console.WriteLine($"\r✓ Uploaded: {successCount}/{vocabulary.GetArrayLength()} | Skipped: {skippedCount} | Errors: {errorCount}");
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                // Item already exists, skip it
                skippedCount++;
                Console.WriteLine($"\r✓ Uploaded: {successCount}/{vocabulary.GetArrayLength()} | Skipped: {skippedCount} | Errors: {errorCount}");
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
        Console.WriteLine($"Total items: {vocabulary.GetArrayLength()}");

        return new SeederResult
        {
            TotalItems = vocabulary.GetArrayLength(),
            SuccessCount = successCount,
            SkippedCount = skippedCount,
            ErrorCount = errorCount
        };
    }
}
