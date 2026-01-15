using Lead_Triage_NLP.DataSeeder.Models;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Mappers;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Mappers;
using Microsoft.Azure.Cosmos;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.DataSeeder.Seeders;

public class ContactLeadSeeder
{
    private readonly CosmosClient _cosmosClient;
    private readonly IContactRequestsService _contactRequestsService;
    private readonly IContactLeadsService _contactLeadsService;
    private readonly string _sourceDatabaseName;
    private readonly string _sourceContainerName;
    private readonly string _targetDatabaseName;
    private readonly string _targetContainerName;
    private readonly string _partitionKeyPath;

    public ContactLeadSeeder(
        CosmosClient cosmosClient,
        IContactRequestsService contactRequestsService,
        IContactLeadsService contactLeadsService,
        string sourceDatabaseName,
        string sourceContainerName,
        string targetDatabaseName,
        string targetContainerName,
        string partitionKeyPath)
    {
        _cosmosClient = cosmosClient;
        _contactRequestsService = contactRequestsService;
        _contactLeadsService = contactLeadsService;
        _sourceDatabaseName = sourceDatabaseName;
        _sourceContainerName = sourceContainerName;
        _targetDatabaseName = targetDatabaseName;
        _targetContainerName = targetContainerName;
        _partitionKeyPath = partitionKeyPath;
    }

    public async Task<SeederResult> SeedAsync()
    {
        Console.WriteLine("=== Contact Lead Seeder ===");
        Console.WriteLine($"Source Database: {_sourceDatabaseName}");
        Console.WriteLine($"Source Container: {_sourceContainerName}");
        Console.WriteLine($"Target Database: {_targetDatabaseName}");
        Console.WriteLine($"Target Container: {_targetContainerName}");
        

        // Get or create target database
        var database = await _cosmosClient.CreateDatabaseIfNotExistsAsync(_targetDatabaseName);
        Console.WriteLine($"✓ Target Database '{_targetDatabaseName}' ready");

        // Get or create target container
        var containerResponse = await database.Database.CreateContainerIfNotExistsAsync(
            new ContainerProperties
            {
                Id = _targetContainerName,
                PartitionKeyPath = _partitionKeyPath
            }
        );
        var targetContainer = containerResponse.Container;
        Console.WriteLine($"✓ Target Container '{_targetContainerName}' ready");
        Console.WriteLine();

        // Load contact requests from source container
        Console.WriteLine("Loading contact requests from source...");
        var sourceContainer = _cosmosClient.GetContainer(_sourceDatabaseName, _sourceContainerName);
        var contactRequests = await GetContactRequestsFromSourceAsync(sourceContainer);
        
        if (contactRequests == null || contactRequests.Count == 0)
        {
            Console.WriteLine("No contact requests found in source container.");
            return new SeederResult
            {
                TotalItems = 0,
                SuccessCount = 0,
                SkippedCount = 0,
                ErrorCount = 0
            };
        }

        Console.WriteLine($"✓ Loaded {contactRequests.Count} contact requests");
        Console.WriteLine();

        // Convert to ContactLeads
        Console.WriteLine("Converting ContactRequests to ContactLeads...");
        var contactLeads = ContactLeadDomainMapper.ToContactLeads(contactRequests);
        Console.WriteLine($"✓ Converted {contactLeads.Count} contact leads");
        Console.WriteLine();

        // Enrich with terms and sentiment scores
        Console.WriteLine("Enriching contact leads with NLP analysis...");
        Console.WriteLine("  - Identifying terms from vocabulary...");
        _contactLeadsService.EnrichContactLeadsWithTerms(contactLeads);
        Console.WriteLine("  ✓ Terms identified");
        
        Console.WriteLine("  - Calculating TF-IDF scores and sentiment...");
        _contactLeadsService.EnrichContactLeadsWithSentimentScores(contactLeads);
        Console.WriteLine("  ✓ Sentiment scores calculated");
        Console.WriteLine();

        // Upload enriched contact leads to target container
        Console.WriteLine($"Uploading {contactLeads.Count} enriched contact leads...");
        Console.WriteLine();

        int successCount = 0;
        int errorCount = 0;
        int skippedCount = 0;

        // var jsonOptions = new JsonSerializerOptions
        // {
        //     PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        //     DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        //     WriteIndented = false
        // };

        foreach (var lead in contactLeads)
        {
            try
            {
                // Convert domain entity to CosmosDB model
                var model = ContactLeadDbMapper.ToCosmosDbModel(lead);

                // Upload to Cosmos DB
                await targetContainer.CreateItemAsync(model, new PartitionKey(lead.Id.ToString()));
                successCount++;
                Console.WriteLine($"\r✓ Uploaded: {successCount}/{contactLeads.Count} | Skipped: {skippedCount} | Errors: {errorCount}");
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                // Item already exists, skip it
                skippedCount++;
                Console.WriteLine($"\r✓ Uploaded: {successCount}/{contactLeads.Count} | Skipped: {skippedCount} | Errors: {errorCount}");
            }
            catch (Exception ex)
            {
                errorCount++;
                Console.WriteLine();
                Console.WriteLine($"✗ Error uploading lead {lead.Id}: {ex.Message}");
            }
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("=== Upload Complete ===");
        Console.WriteLine($"Successfully uploaded: {successCount}");
        Console.WriteLine($"Skipped (already exist): {skippedCount}");
        Console.WriteLine($"Errors: {errorCount}");
        Console.WriteLine($"Total items: {contactLeads.Count}");

        return new SeederResult
        {
            TotalItems = contactLeads.Count,
            SuccessCount = successCount,
            SkippedCount = skippedCount,
            ErrorCount = errorCount
        };
    }

    private async Task<List<ContactRequest>> GetContactRequestsFromSourceAsync(Container sourceContainer)
    {
        try
        {
            var query = new QueryDefinition("SELECT * FROM c");
            var iterator = sourceContainer.GetItemQueryIterator<ContactRequest>(query);
            
            var contactRequests = new List<ContactRequest>();
            
            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                contactRequests.AddRange(response);
            }

            return contactRequests;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading contact requests from source: {ex.Message}");
            return new List<ContactRequest>();
        }
    }
}
