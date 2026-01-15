using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Domain.Services;
using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Application.Services;
using Lead_Triage_NLP.Domain.Repositories;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Repositories;
using Microsoft.Azure.Cosmos;


var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureAppConfiguration((context, config) =>
    {
        // Add local.settings.json for local development
        config.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
              .AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;
        
        // Register CosmosClient - read from Values section in local.settings.json
        var cosmosEndpoint = configuration["CosmosDb:AccountEndpoint"] 
            ?? configuration["Values:CosmosDb:AccountEndpoint"]
            ?? throw new InvalidOperationException("CosmosDb:AccountEndpoint not configured");
        var cosmosKey = configuration["CosmosDb:AccountKey"] 
            ?? configuration["Values:CosmosDb:AccountKey"]
            ?? throw new InvalidOperationException("CosmosDb:AccountKey not configured");
        
        services.AddSingleton<CosmosClient>(sp => new CosmosClient(cosmosEndpoint, cosmosKey));
        
        // Add memory cache for caching vocabulary statistics
        services.AddMemoryCache();
        
        // Register repositories
        services.AddScoped<IContactRequestsRepository, ContactRequestsRepository>();
        services.AddScoped<IContactLeadsRepository, ContactLeadsRepository>();
        services.AddScoped<IVocabularyRepository, VocabularyRepository>();
        // Register domain services
        services.AddScoped<IContactRequestsService, ContactRequestsService>();
        services.AddScoped<IContactLeadsService, ContactLeadsService>();
        services.AddScoped<IVocabularyService, VocabularyService>();
        services.AddScoped<INLP_TF_IDF_Service, NLP_TF_IDF_Service>();
        // Register application services
        services.AddScoped<IVocabularyAppService, VocabularyAppService>();
        services.AddScoped<IContactRequestsAppService, ContactRequestsAppService>();
        services.AddScoped<IContactLeadsAppService, ContactLeadsAppService>();
    })
    .Build();

host.Run();