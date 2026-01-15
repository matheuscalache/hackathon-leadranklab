using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Repositories;
using Lead_Triage_NLP.Domain.Services;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Repositories;
using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Application.Services;
using Lead_Triage_NLP.API.Endpoints;
using Microsoft.Azure.Cosmos;

namespace Lead_Triage_NLP.API;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Lead Triage NLP API",
                Version = "v1",
                Description = "API for triaging contact requests using Natural Language Processing with TF-IDF scoring"
            });
        });

        // Register CosmosClient
        var cosmosEndpoint = builder.Configuration["CosmosDb:AccountEndpoint"] 
            ?? throw new InvalidOperationException("CosmosDb:AccountEndpoint not configured");
        var cosmosKey = builder.Configuration["CosmosDb:AccountKey"] 
            ?? throw new InvalidOperationException("CosmosDb:AccountKey not configured");
        
        builder.Services.AddSingleton<CosmosClient>(sp => new CosmosClient(cosmosEndpoint, cosmosKey));
        
        // Add memory cache for caching vocabulary
        builder.Services.AddMemoryCache();

        // Register repositories
        builder.Services.AddScoped<IVocabularyRepository, VocabularyRepository>();
        builder.Services.AddScoped<IContactRequestsRepository, ContactRequestsRepository>();
        builder.Services.AddScoped<IContactLeadsRepository, ContactLeadsRepository>();

        // Register domain services
        builder.Services.AddScoped<IVocabularyService, VocabularyService>();
        builder.Services.AddScoped<IContactRequestsService, ContactRequestsService>();
        builder.Services.AddScoped<IContactLeadsService, ContactLeadsService>();

        // Register application services
        builder.Services.AddScoped<IContactRequestsAppService, ContactRequestsAppService>();
        builder.Services.AddScoped<IContactLeadsAppService, ContactLeadsAppService>();
        builder.Services.AddScoped<IVocabularyAppService, VocabularyAppService>();
    
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Lead Triage NLP API v1");
            options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
        });

        app.UseHttpsRedirection();

        app.MapVocabularyEndpoints();
        app.MapContactRequestEndpoints();
        app.MapContactLeadEndpoints();

        app.Run();
    }
}