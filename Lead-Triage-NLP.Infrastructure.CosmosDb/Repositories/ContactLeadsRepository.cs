using Microsoft.Azure.Cosmos;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Repositories;
using Lead_Triage_NLP.Domain.Models;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Models;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Mappers;
using System.Globalization;
using Lead_Triage_NLP.Entities;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Repositories;

public class ContactLeadsRepository : IContactLeadsRepository
{
    private readonly Container _container;
    private const string DatabaseName = "lead-triage-nlp";
    private const string ContainerName = "contact-leads";

    public ContactLeadsRepository(CosmosClient cosmosClient)
    {
        _container = cosmosClient.GetContainer(DatabaseName, ContainerName);
    }

    /// <summary>
    /// Load contact requests from Cosmos DB
    /// </summary>
    /// <returns></returns>
    public List<ContactLead> GetContactLeads(ContactLeadFilters? filters = null)
    {
        var contactLeads = new List<ContactLead>();
        
        try
        {
            // Build WHERE clause based on filters
            string whereClause = CreateWhereClause(filters);

            var query = new QueryDefinition($"SELECT * FROM c {whereClause}");            
            var iterator = _container.GetItemQueryIterator<ContactLeadCosmosDbModel>(query);

            while (iterator.HasMoreResults)
            {
                var response = iterator.ReadNextAsync().GetAwaiter().GetResult();
                contactLeads.AddRange(response.Select(ContactLeadDbMapper.ToDomainEntity));
            }

            return contactLeads;
        }
        catch (CosmosException ex)
        {
            // Log the exception (you might want to add a logging framework)
            Console.WriteLine($"Cosmos DB error: {ex.StatusCode} - {ex.Message}");
            return contactLeads;
        }
        catch (Exception ex)
        {
            // Log the exception
            Console.WriteLine($"Error loading contact requests: {ex.Message}");
            return contactLeads;
        }
    }

    /// <summary>
    /// Load contact leads with pagination from Cosmos DB
    /// </summary>
    public PaginatedResult<ContactLead> GetContactLeadsPaginated(
        int page = 1,
        int pageSize = 10,
        ContactLeadSortBy sortBy = ContactLeadSortBy.IntentScore,
        SortOrder sortOrder = SortOrder.Descending,
        ContactLeadFilters? filters = null)
    {
        try
        {
            // Ensure valid page number
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            // Build WHERE clause based on filters
            string whereClause = CreateWhereClause(filters);

            // Get total count first
            var countQuery = new QueryDefinition($"SELECT VALUE COUNT(1) FROM c {whereClause}");
            var countIterator = _container.GetItemQueryIterator<int>(countQuery);
            var totalCount = 0;

            while (countIterator.HasMoreResults)
            {
                var countResponse = countIterator.ReadNextAsync().GetAwaiter().GetResult();
                totalCount = countResponse.FirstOrDefault();
            }

            // Build ORDER BY clause based on sort parameters
            var sortField = sortBy switch
            {
                ContactLeadSortBy.IntentScore => "c.intentScore",
                ContactLeadSortBy.Sentiment => "c.sentiment",
                ContactLeadSortBy.Email => "c.email",
                ContactLeadSortBy.DateCreated => "c.dateCreated",
                _ => "c.intentScore"
            };
            var sortDirection = sortOrder == SortOrder.Ascending ? "ASC" : "DESC";
            var orderByClause = $"ORDER BY {sortField} {sortDirection}";

            // Get paginated data with sorting
            var offset = (page - 1) * pageSize;
            var query = new QueryDefinition($"SELECT * FROM c {whereClause} {orderByClause} OFFSET {offset} LIMIT {pageSize}");
            var iterator = _container.GetItemQueryIterator<ContactLeadCosmosDbModel>(query);

            var contactLeads = new List<ContactLead>();

            while (iterator.HasMoreResults)
            {
                var response = iterator.ReadNextAsync().GetAwaiter().GetResult();
                contactLeads.AddRange(response.Select(ContactLeadDbMapper.ToDomainEntity));
            }

            return new PaginatedResult<ContactLead>
            {
                Items = contactLeads.ToArray(),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
        catch (CosmosException ex)
        {
            Console.WriteLine($"Cosmos DB error: {ex.StatusCode} - {ex.Message}");
            return new PaginatedResult<ContactLead>
            {
                Items = Array.Empty<ContactLead>(),
                Page = page,
                PageSize = pageSize,
                TotalCount = 0
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading contact leads: {ex.Message}");
            return new PaginatedResult<ContactLead>
            {
                Items = Array.Empty<ContactLead>(),
                Page = page,
                PageSize = pageSize,
                TotalCount = 0
            };
        }
    }

    private static string CreateWhereClause(ContactLeadFilters? filters)
    {
        List<string> whereConditions = new List<string>();

        if (filters != null)
        {
            if (filters.Sentiment.HasValue)
            {
                whereConditions.Add($"c.sentiment = {(int)filters.Sentiment.Value}");
            }

            if (filters.ScoreMin.HasValue)
            {
                whereConditions.Add($"c.intentScore >= {filters.ScoreMin.Value.ToString("G", CultureInfo.InvariantCulture)}");
            }

            if (filters.ScoreMax.HasValue)
            {
                whereConditions.Add($"c.intentScore <= {filters.ScoreMax.Value.ToString("G", CultureInfo.InvariantCulture)}");
            }

            if (filters.DateFrom.HasValue)
            {
                whereConditions.Add($"c.dateCreated >= '{filters.DateFrom.Value:yyyy-MM-ddTHH:mm:ss}'");
            }

            if (filters.DateTo.HasValue)
            {
                whereConditions.Add($"c.dateCreated <= '{filters.DateTo.Value:yyyy-MM-ddTHH:mm:ss}'");
            }

            if (filters.IsArchived.HasValue)
            {
                whereConditions.Add($"c.isArchived = {filters.IsArchived.Value.ToString().ToLower()}");
            }
        }

        var whereClause = whereConditions.Count > 0
            ? "WHERE " + string.Join(" AND ", whereConditions)
            : string.Empty;
        return whereClause;
    }

    public async Task<ContactLeadStatistics> GetContactLeadStatistics()
    {
        try
        {
            var statistics = new ContactLeadStatistics();

            // Get total count
            var countQuery = "SELECT VALUE COUNT(1) FROM c";
            var countIterator = _container.GetItemQueryIterator<int>(countQuery);
            if (countIterator.HasMoreResults)
            {
                var response = await countIterator.ReadNextAsync();
                statistics.TotalLeads = response.FirstOrDefault();
            }

            // Get count by each sentiment
            var sentiments = new[]
            {
                (nameof(MessageSentiment.High), (int)MessageSentiment.High),
                (nameof(MessageSentiment.Medium), (int)MessageSentiment.Medium),
                (nameof(MessageSentiment.Neutral), (int)MessageSentiment.Neutral),
                (nameof(MessageSentiment.MediumLow), (int)MessageSentiment.MediumLow),
                (nameof(MessageSentiment.Low), (int)MessageSentiment.Low)
            };

            foreach (var (propertyName, sentimentValue) in sentiments)
            {
                var sentimentQuery = $"SELECT VALUE COUNT(1) FROM c WHERE c.sentiment = {sentimentValue}";
                var sentimentIterator = _container.GetItemQueryIterator<int>(sentimentQuery);
                if (sentimentIterator.HasMoreResults)
                {
                    var response = await sentimentIterator.ReadNextAsync();
                    var count = response.FirstOrDefault();

                    typeof(ContactLeadStatistics).GetProperty($"{propertyName}Sentiment")?.SetValue(statistics, count);
                }
            }

            // Get average intent score
            var avgQuery = "SELECT VALUE AVG(c.intentScore) FROM c";
            var avgIterator = _container.GetItemQueryIterator<double>(avgQuery);
            if (avgIterator.HasMoreResults)
            {
                var response = await avgIterator.ReadNextAsync();
                statistics.AverageIntentScore = response.FirstOrDefault();
            }

            return statistics;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading contact request statistics: {ex.Message}");
            return new ContactLeadStatistics();
        }
    }

    /// <summary>
    /// Update the archive status of a contact lead
    /// </summary>
    /// <param name="id">The ID of the contact lead</param>
    /// <param name="isArchived">Whether to archive or unarchive the lead</param>
    /// <returns>True if successful, false otherwise</returns>
    public async Task<bool> UpdateArchiveStatusAsync(Guid id, bool isArchived)
    {
        try
        {
            var idString = id.ToString();
            var partitionKey = new PartitionKey(idString);

            // Use Patch operations for partial update (more efficient and avoids serialization issues)
            var patchOperations = new List<PatchOperation>
            {
                PatchOperation.Set("/isArchived", isArchived),
                PatchOperation.Set<DateTime?>("/dateArchived", isArchived ? DateTime.UtcNow : null)
            };

            await _container.PatchItemAsync<ContactLeadCosmosDbModel>(
                idString,
                partitionKey,
                patchOperations);

            return true;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"Contact lead not found: {id}");
            return false;
        }
        catch (CosmosException ex)
        {
            Console.WriteLine($"Cosmos DB error updating archive status: {ex.StatusCode} - {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating archive status: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Update a contact lead in Cosmos DB
    /// </summary>
    /// <param name="contactLead">The contact lead to update</param>
    /// <returns>True if successful, false otherwise</returns>
    public async Task<bool> UpdateContactLeadAsync(ContactLead contactLead)
    {
        try
        {
            var idString = contactLead.Id.ToString();
            var partitionKey = new PartitionKey(idString);

            // Map to CosmosDB model to get the terms in the correct format
            var cosmosModel = ContactLeadDbMapper.ToCosmosDbModel(contactLead);

            // Use Patch operations for partial update (more efficient and avoids serialization issues)
            var patchOperations = new List<PatchOperation>
            {
                PatchOperation.Set("/intentScore", contactLead.IntentScore),
                PatchOperation.Set("/sentiment", contactLead.Sentiment.HasValue ? (int)contactLead.Sentiment.Value : (int?)null),
                PatchOperation.Set("/terms", cosmosModel.Terms)
            };

            await _container.PatchItemAsync<ContactLeadCosmosDbModel>(
                idString,
                partitionKey,
                patchOperations);

            return true;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"Contact lead not found: {contactLead.Id}");
            return false;
        }
        catch (CosmosException ex)
        {
            Console.WriteLine($"Cosmos DB error updating contact lead: {ex.StatusCode} - {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating contact lead: {ex.Message}");
            return false;
        }
    }
}
