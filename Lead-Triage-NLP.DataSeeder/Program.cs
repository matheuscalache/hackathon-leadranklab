using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Lead_Triage_NLP.DataSeeder.Seeders;
using Lead_Triage_NLP.DataSeeder.Models;
using Lead_Triage_NLP.Domain.Services;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Repositories;
using Lead_Triage_NLP.Domain.Services.Interfaces;

// Build configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Get configuration values
var endpoint = configuration["CosmosDb:AccountEndpoint"] ?? throw new Exception("AccountEndpoint not configured");
var key = configuration["CosmosDb:AccountKey"] ?? throw new Exception("AccountKey not configured");
var databaseName = configuration["CosmosDb:DatabaseName"] ?? throw new Exception("DatabaseName not configured");

// Contact Requests configuration
var contactRequestsContainerName = configuration["ContactRequests:ContainerName"] ?? throw new Exception("ContactRequests:ContainerName not configured");
var contactRequestsPartitionKeyPath = configuration["ContactRequests:PartitionKeyPath"] ?? throw new Exception("ContactRequests:PartitionKeyPath not configured");
var contactRequestsDataFilePath = configuration["ContactRequests:DataFile"] ?? throw new Exception("ContactRequests:DataFile not configured");

// Vocabulary configuration
var vocabularyContainerName = configuration["Vocabulary:ContainerName"] ?? throw new Exception("Vocabulary:ContainerName not configured");
var vocabularyPartitionKeyPath = configuration["Vocabulary:PartitionKeyPath"] ?? throw new Exception("Vocabulary:PartitionKeyPath not configured");
var vocabularyDataFilePath = configuration["Vocabulary:DataFile"] ?? throw new Exception("Vocabulary:DataFile not configured");

// Canonical vocabulary configuration
var canonicalVocabularyContainerName = configuration["CanonicalVocabulary:ContainerName"] ?? throw new Exception("CanonicalVocabulary:ContainerName not configured");
var canonicalVocabularyPartitionKeyPath = configuration["CanonicalVocabulary:PartitionKeyPath"] ?? throw new Exception("CanonicalVocabulary:PartitionKeyPath not configured");
var canonicalVocabularyDataFilePath = configuration["CanonicalVocabulary:DataFile"] ?? throw new Exception("CanonicalVocabulary:DataFile not configured");

// Contact Leads configuration
var contactLeadsContainerName = configuration["ContactLeads:ContainerName"] ?? throw new Exception("ContactLeads:ContainerName not configured");
var contactLeadsPartitionKeyPath = configuration["ContactLeads:PartitionKeyPath"] ?? throw new Exception("ContactLeads:PartitionKeyPath not configured");

Console.WriteLine("=== Lead Triage NLP - Data Seeder ===");
Console.WriteLine($"Endpoint: {endpoint}");
Console.WriteLine($"Database: {databaseName}");
Console.WriteLine();

try
{
    // Initialize Cosmos Client with proper serialization options
    var cosmosClientOptions = new CosmosClientOptions
    {
        SerializerOptions = new CosmosSerializationOptions
        {
            PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
        }
    };
    
    var cosmosClient = new CosmosClient(endpoint, key, cosmosClientOptions);
    Console.WriteLine("✓ Connected to Cosmos DB");
    Console.WriteLine();

    // Run Contact Requests Seeder
    SeederResult contactRequestsSeederResult = await RunContactRequestsSeeder(
        databaseName, 
        contactRequestsContainerName, 
        contactRequestsPartitionKeyPath, 
        contactRequestsDataFilePath, 
        cosmosClient);

    Console.WriteLine();

    // Run Vocabulary Seeder
    SeederResult vocabularySeederResult = await RunVocabularySeeder(
        databaseName, 
        vocabularyContainerName, 
        vocabularyPartitionKeyPath, 
        vocabularyDataFilePath, 
        cosmosClient);

    Console.WriteLine();

    // Run Canonical Vocabulary Seeder
    SeederResult canonicalVocabularySeederResult = await RunCanonicalVocabularySeeder(
        databaseName, 
        canonicalVocabularyContainerName, 
        canonicalVocabularyPartitionKeyPath, 
        canonicalVocabularyDataFilePath, 
        cosmosClient);

    Console.WriteLine();

    // Run Contact Lead Seeder
    SeederResult contactLeadSeederResult = await RunContactLeadSeeder(
        databaseName,
        contactRequestsContainerName,
        databaseName,
        contactLeadsContainerName,
        contactLeadsPartitionKeyPath,
        cosmosClient);

    Console.WriteLine();

    // Exit with appropriate code
    var totalErrors = contactRequestsSeederResult.ErrorCount + vocabularySeederResult.ErrorCount + contactLeadSeederResult.ErrorCount;
    Environment.Exit(totalErrors > 0 ? 1 : 0);
}
catch (Exception ex)
{
    Console.WriteLine($"✗ Fatal error: {ex.Message}");
    Console.WriteLine(ex.StackTrace);
    Environment.Exit(1);
}

async Task<SeederResult> RunVocabularySeeder(string databaseName, string containerName, string partitionKeyPath, string dataFilePath, CosmosClient cosmosClient)
{
    var seeder = new VocabularySeeder(
        cosmosClient,
        databaseName,
        containerName,
        partitionKeyPath,
        dataFilePath);

    var result = await seeder.SeedAsync();
    return result;
}

async Task<SeederResult> RunCanonicalVocabularySeeder(string databaseName, string containerName, string partitionKeyPath, string dataFilePath, CosmosClient cosmosClient)
{
    var seeder = new CanonicalVocabularySeeder(
        cosmosClient,
        databaseName,
        containerName,
        partitionKeyPath,
        dataFilePath);

    var result = await seeder.SeedAsync();
    return result;
}

static async Task<SeederResult> RunContactRequestsSeeder(string databaseName, string containerName, string partitionKeyPath, string dataFilePath, CosmosClient cosmosClient)
{
    // Create and run the seeder
    var seeder = new ContactRequestSeeder(
        cosmosClient,
        databaseName,
        containerName,
        partitionKeyPath,
        dataFilePath);

    var result = await seeder.SeedAsync();
    return result;
}

static async Task<SeederResult> RunContactLeadSeeder(
    string sourceDatabaseName,
    string sourceContainerName,
    string targetDatabaseName,
    string targetContainerName,
    string partitionKeyPath,
    CosmosClient cosmosClient)
{
    // Create dependencies
    var vocabularyRepository = new VocabularyRepository(cosmosClient);
    var contactRequestsRepository = new ContactRequestsRepository(cosmosClient);
    var contactLeadsRepository = new ContactLeadsRepository(cosmosClient);
    var contactRequestsService = new ContactRequestsService(contactRequestsRepository);
    var nlpService = new NLP_TF_IDF_Service();
    var contactLeadsService = new ContactLeadsService(contactLeadsRepository, vocabularyRepository, nlpService);

    // Create and run the seeder
    var seeder = new ContactLeadSeeder(
        cosmosClient,
        contactRequestsService,
        contactLeadsService,
        sourceDatabaseName,
        sourceContainerName,
        targetDatabaseName,
        targetContainerName,
        partitionKeyPath);

    var result = await seeder.SeedAsync();
    return result;
}