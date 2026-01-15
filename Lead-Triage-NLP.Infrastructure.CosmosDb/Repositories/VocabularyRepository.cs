using Microsoft.Azure.Cosmos;
using Lead_Triage_NLP.Domain.Repositories;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Mappers;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Models;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Repositories;

public class VocabularyRepository : IVocabularyRepository
{
    private readonly Container _container;
    private const string DatabaseName = "lead-triage-nlp";
    private const string ContainerName = "broker-vocabulary";

    public VocabularyRepository(CosmosClient cosmosClient)
    {
        _container = cosmosClient.GetContainer(DatabaseName, ContainerName);
    }

    /// <summary>
    /// Load vocabulary from Cosmos DB
    /// </summary>
    /// <returns></returns>
    public List<Vocabulary> GetVocabulary()
    {
        var vocabulary = new List<Vocabulary>();

        try
        {
            var query = new QueryDefinition("SELECT * FROM c");
            var iterator = _container.GetItemQueryIterator<VocabularyCosmosDbModel>(query);

            while (iterator.HasMoreResults)
            {
                var response = iterator.ReadNextAsync().GetAwaiter().GetResult();

                // Map Cosmos DB model to domain entity
                foreach (var item in response)
                {
                    vocabulary.Add(VocabularyMapper.ToEntity(item));
                }
            }

            return vocabulary;
        }
        catch (CosmosException ex)
        {
            // Log the exception (you might want to add a logging framework)
            Console.WriteLine($"Cosmos DB error: {ex.StatusCode} - {ex.Message}");
            return vocabulary;
        }
        catch (Exception ex)
        {
            // Log the exception
            Console.WriteLine($"Error loading vocabulary: {ex.Message}");
            return vocabulary;
        }
    }

    /// <summary>
    /// Load vocabulary with pagination from Cosmos DB
    /// </summary>
    public PaginatedResult<Vocabulary> GetVocabularyPaginated(
        int page = 1,
        int pageSize = 10,
        VocabularySortBy sortBy = VocabularySortBy.Term,
        SortOrder sortOrder = SortOrder.Ascending)
    {
        try
        {
            // Ensure valid page number
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            // Get total count first
            var countQuery = new QueryDefinition("SELECT VALUE COUNT(1) FROM c");
            var countIterator = _container.GetItemQueryIterator<int>(countQuery);
            var totalCount = 0;

            while (countIterator.HasMoreResults)
            {
                var countResponse = countIterator.ReadNextAsync().GetAwaiter().GetResult();
                totalCount = countResponse.FirstOrDefault();
            }

            // Build ORDER BY clause based on sort parameters
            var sortField = sortBy == VocabularySortBy.Term ? "c.term" : "c.weight";
            var sortDirection = sortOrder == SortOrder.Ascending ? "ASC" : "DESC";
            var orderByClause = $"ORDER BY {sortField} {sortDirection}";

            // Get paginated data with sorting
            var offset = (page - 1) * pageSize;
            var query = new QueryDefinition($"SELECT * FROM c {orderByClause} OFFSET {offset} LIMIT {pageSize}");
            var iterator = _container.GetItemQueryIterator<VocabularyCosmosDbModel>(query);

            var vocabulary = new List<Vocabulary>();

            while (iterator.HasMoreResults)
            {
                var response = iterator.ReadNextAsync().GetAwaiter().GetResult();

                foreach (var item in response)
                {
                    vocabulary.Add(VocabularyMapper.ToEntity(item));
                }
            }

            return new PaginatedResult<Vocabulary>
            {
                Items = vocabulary.ToArray(),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
        catch (CosmosException ex)
        {
            Console.WriteLine($"Cosmos DB error: {ex.StatusCode} - {ex.Message}");
            return new PaginatedResult<Vocabulary>
            {
                Items = Array.Empty<Vocabulary>(),
                Page = page,
                PageSize = pageSize,
                TotalCount = 0
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading vocabulary: {ex.Message}");
            return new PaginatedResult<Vocabulary>
            {
                Items = Array.Empty<Vocabulary>(),
                Page = page,
                PageSize = pageSize,
                TotalCount = 0
            };
        }
    }

    public async Task<VocabularyStatistics> GetVocabularyStatistics()
    {
        try
        {
            var statistics = new VocabularyStatistics();

            // Get total count
            var countQuery = "SELECT VALUE COUNT(1) FROM c";
            var countIterator = _container.GetItemQueryIterator<int>(countQuery);
            if (countIterator.HasMoreResults)
            {
                var response = await countIterator.ReadNextAsync();
                statistics.TotalTerms = response.FirstOrDefault();
            }

            // Get count by each category based on weight ranges
            var categories = new[]
            {
                // Super Intent: weight >= 0.6 AND weight <= 1.0
                ("SELECT VALUE COUNT(1) FROM c WHERE c.weight >= 0.6 AND c.weight <= 1.0", nameof(VocabularyStatistics.SuperIntent)),
                // Intent: weight >= 0.1 AND weight < 0.6
                ("SELECT VALUE COUNT(1) FROM c WHERE c.weight >= 0.1 AND c.weight < 0.6", nameof(VocabularyStatistics.Intent)),
                // Neutral: weight = 0.0
                ("SELECT VALUE COUNT(1) FROM c WHERE c.weight = 0.0", nameof(VocabularyStatistics.Neutral)),
                // Negative: weight > -0.5 AND weight < 0.0
                ("SELECT VALUE COUNT(1) FROM c WHERE c.weight > -0.5 AND c.weight < 0.0", nameof(VocabularyStatistics.Negative)),
                // Super Negative: weight >= -1.0 AND weight <= -0.4
                ("SELECT VALUE COUNT(1) FROM c WHERE c.weight >= -1.0 AND c.weight <= -0.4", nameof(VocabularyStatistics.SuperNegative))
            };

            foreach (var (categoryQuery, propertyName) in categories)
            {
                var categoryIterator = _container.GetItemQueryIterator<int>(categoryQuery);
                if (categoryIterator.HasMoreResults)
                {
                    var response = await categoryIterator.ReadNextAsync();
                    var count = response.FirstOrDefault();

                    typeof(VocabularyStatistics).GetProperty(propertyName)?.SetValue(statistics, count);
                }
            }

            return statistics;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading vocabulary statistics: {ex.Message}");
            return new VocabularyStatistics();
        }
    }
}
