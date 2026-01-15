using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Lead_Triage_NLP.API.Endpoints;

public static class VocabularyEndpoints
{
    private const string CacheKeyPrefix = "Vocabulary";
    private const string StatisticsCacheKey = "VocabularyStatistics";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public static void MapVocabularyEndpoints(this WebApplication app)
    {
        app.MapGet("/vocabulary", async (
            HttpContext context,
            IVocabularyAppService vocabularyAppService,
            IMemoryCache cache,
            IConfiguration configuration) =>
        {
            // Parse query parameters for pagination
            var pageParam = context.Request.Query["page"].ToString();
            var pageSizeParam = context.Request.Query["pageSize"].ToString();
            var sortByParam = context.Request.Query["sortBy"].ToString();
            var sortOrderParam = context.Request.Query["sortOrder"].ToString();

            int page = 1;
            int defaultPageSize = configuration.GetValue<int>("PaginationVocabulary:DefaultPageSize", 10);
            int maxPageSize = configuration.GetValue<int>("PaginationVocabulary:MaxPageSize", 100);
            int pageSize = defaultPageSize;
            VocabularySortBy sortBy = VocabularySortBy.Term;
            SortOrder sortOrder = SortOrder.Ascending;

            if (!string.IsNullOrEmpty(pageParam) && int.TryParse(pageParam, out var parsedPage))
            {
                page = parsedPage > 0 ? parsedPage : 1;
            }

            if (!string.IsNullOrEmpty(pageSizeParam) && int.TryParse(pageSizeParam, out var parsedPageSize))
            {
                pageSize = parsedPageSize > 0 && parsedPageSize <= maxPageSize ? parsedPageSize : defaultPageSize;
            }

            if (!string.IsNullOrEmpty(sortByParam) && Enum.TryParse<VocabularySortBy>(sortByParam, true, out var parsedSortBy))
            {
                sortBy = parsedSortBy;
            }

            if (!string.IsNullOrEmpty(sortOrderParam) && Enum.TryParse<SortOrder>(sortOrderParam, true, out var parsedSortOrder))
            {
                sortOrder = parsedSortOrder;
            }

            // Use pagination if page parameter is provided, otherwise return all
            if (!string.IsNullOrEmpty(pageParam))
            {
                var cacheKey = $"{CacheKeyPrefix}_Page_{page}_{pageSize}_{sortBy}_{sortOrder}";
                var paginatedVocabulary = cache.GetOrCreate(cacheKey, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                    return vocabularyAppService.GetVocabularyPaginated(page, pageSize, sortBy, sortOrder);
                });
                return Results.Ok(paginatedVocabulary);
            }
            else
            {
                var cacheKey = $"{CacheKeyPrefix}_All";
                var vocabulary = cache.GetOrCreate(cacheKey, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                    return vocabularyAppService.GetAllVocabularyTerms();
                });
                return Results.Ok(vocabulary);
            }
        })
        .WithName("GetVocabulary")
        .WithTags("Vocabulary")
        .WithSummary("Get all vocabulary terms")
        .WithDescription("Retrieves all vocabulary terms used for TF-IDF scoring. Each term includes its weight and intent level (high, medium, or low) for lead triage classification. Supports optional pagination via 'page' and 'pageSize' query parameters, and sorting via 'sortBy' (Term, Weight) and 'sortOrder' (Ascending, Descending) parameters.")
        .Produces<IEnumerable<Vocabulary>>(StatusCodes.Status200OK)
        .Produces<PaginatedResult<Vocabulary>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);

        app.MapGet("/vocabulary/statistics", (IVocabularyAppService vocabularyAppService, IMemoryCache cache) =>
        {
            var statistics = cache.GetOrCreate(StatisticsCacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return vocabularyAppService.GetVocabularyStatistics();
            });
            return statistics;
        })
        .WithName("GetVocabularyStatistics")
        .WithTags("Vocabulary")
        .WithSummary("Get vocabulary statistics")
        .WithDescription("Retrieves statistical data about vocabulary terms including total count, distribution by intent level, and aggregate weight metrics.")
        .Produces<VocabularyStatistics>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
    }
}
