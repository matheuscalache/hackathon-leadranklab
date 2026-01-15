using Microsoft.Azure.Cosmos;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Repositories;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Repositories;

public class ContactRequestsRepository : IContactRequestsRepository
{
    private readonly Container _container;
    private const string DatabaseName = "lead-triage-nlp";
    private const string ContainerName = "contact-requests";
    public ContactRequestsRepository(CosmosClient cosmosClient)
    {
        _container = cosmosClient.GetContainer(DatabaseName, ContainerName);
    }

    /// <summary>
    /// Load contact requests from Cosmos DB
    /// </summary>
    /// <returns></returns>
    public ContactRequest[]? GetContactRequests()
    {
        try
        {
            var query = new QueryDefinition("SELECT * FROM c");
            var iterator = _container.GetItemQueryIterator<ContactRequest>(query);

            var contactRequests = new List<ContactRequest>();
            
            while (iterator.HasMoreResults)
            {
                var response = iterator.ReadNextAsync().GetAwaiter().GetResult();
                contactRequests.AddRange(response);
            }

            return contactRequests.ToArray();
        }
        catch (CosmosException ex)
        {
            // Log the exception (you might want to add a logging framework)
            Console.WriteLine($"Cosmos DB error: {ex.StatusCode} - {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            // Log the exception
            Console.WriteLine($"Error loading contact requests: {ex.Message}");
            return null;
        }
    }
}
