using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Models;
using Lead_Triage_NLP.Entities;
using Microsoft.Extensions.Caching.Memory;
using System.Globalization;

namespace Lead_Triage_NLP.API.Endpoints;

public static class ContactLeadEndpoints
{
    private const string CacheKeyPrefix = "ContactLeads";
    private const string StatisticsCacheKey = "ContactLeadStatistics";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public static void MapContactLeadEndpoints(this WebApplication app)
    {
        app.MapGet("/contact-leads", async (
            HttpContext context,
            IContactLeadsAppService contactLeadsAppService,
            IMemoryCache cache,
            IConfiguration configuration) =>
        {
            // Parse query parameters for pagination
            var pageParam = context.Request.Query["page"].ToString();
            var pageSizeParam = context.Request.Query["pageSize"].ToString();
            var sortByParam = context.Request.Query["sortBy"].ToString();
            var sortOrderParam = context.Request.Query["sortOrder"].ToString();
            
            // Parse filter parameters
            var sentimentParam = context.Request.Query["sentiment"].ToString();
            var scoreMinParam = context.Request.Query["scoreMin"].ToString();
            var scoreMaxParam = context.Request.Query["scoreMax"].ToString();
            var dateFromParam = context.Request.Query["dateFrom"].ToString();
            var dateToParam = context.Request.Query["dateTo"].ToString();

            int page = 1;
            int defaultPageSize = configuration.GetValue<int>("PaginationContactLeads:DefaultPageSize", 10);
            int maxPageSize = configuration.GetValue<int>("PaginationContactLeads:MaxPageSize", 100);
            int pageSize = defaultPageSize;
            ContactLeadSortBy sortBy = ContactLeadSortBy.IntentScore;
            SortOrder sortOrder = SortOrder.Descending;

            if (!string.IsNullOrEmpty(pageParam) && int.TryParse(pageParam, out var parsedPage))
            {
                page = parsedPage > 0 ? parsedPage : 1;
            }

            if (!string.IsNullOrEmpty(pageSizeParam) && int.TryParse(pageSizeParam, out var parsedPageSize))
            {
                pageSize = parsedPageSize > 0 && parsedPageSize <= maxPageSize ? parsedPageSize : defaultPageSize;
            }

            if (!string.IsNullOrEmpty(sortByParam) && Enum.TryParse<ContactLeadSortBy>(sortByParam, true, out var parsedSortBy))
            {
                sortBy = parsedSortBy;
            }

            if (!string.IsNullOrEmpty(sortOrderParam) && Enum.TryParse<SortOrder>(sortOrderParam, true, out var parsedSortOrder))
            {
                sortOrder = parsedSortOrder;
            }

            // Build filters
            ContactLeadFilters? filters = null;
            var hasFilters = !string.IsNullOrEmpty(sentimentParam) || 
                           !string.IsNullOrEmpty(scoreMinParam) || 
                           !string.IsNullOrEmpty(scoreMaxParam) || 
                           !string.IsNullOrEmpty(dateFromParam) || 
                           !string.IsNullOrEmpty(dateToParam);
            
            if (hasFilters)
            {
                filters = new ContactLeadFilters();
                
                if (!string.IsNullOrEmpty(sentimentParam) && Enum.TryParse<MessageSentiment>(sentimentParam, true, out var parsedSentiment))
                {
                    filters.Sentiment = parsedSentiment;
                }
                
                if (!string.IsNullOrEmpty(scoreMinParam) && double.TryParse(scoreMinParam, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedScoreMin))
                {
                    filters.ScoreMin = parsedScoreMin;
                }
                
                if (!string.IsNullOrEmpty(scoreMaxParam) && double.TryParse(scoreMaxParam, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedScoreMax))
                {
                    filters.ScoreMax = parsedScoreMax;
                }
                
                if (!string.IsNullOrEmpty(dateFromParam) && DateTime.TryParse(dateFromParam, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDateFrom))
                {
                    filters.DateFrom = parsedDateFrom;
                }
                
                if (!string.IsNullOrEmpty(dateToParam) && DateTime.TryParse(dateToParam, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDateTo))
                {
                    filters.DateTo = parsedDateTo;
                }
            }

            // Use pagination if page parameter is provided, otherwise return all
            if (!string.IsNullOrEmpty(pageParam))
            {
                var filterKey = hasFilters ? $"_{filters?.Sentiment}_{filters?.ScoreMin}_{filters?.ScoreMax}_{filters?.DateFrom}_{filters?.DateTo}" : "";
                var cacheKey = $"{CacheKeyPrefix}_Page_{page}_{pageSize}_{sortBy}_{sortOrder}{filterKey}";
                var paginatedContactLeads = cache.GetOrCreate(cacheKey, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                    return contactLeadsAppService.GetContactLeadsPaginated(page, pageSize, sortBy, sortOrder, filters);
                });
                return Results.Ok(paginatedContactLeads);
            }
            else
            {
                var cacheKey = $"{CacheKeyPrefix}_All";
                var contactLeads = cache.GetOrCreate(cacheKey, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                    return contactLeadsAppService.GetContactLeads();
                });
                return Results.Ok(contactLeads);
            }
        })
        .WithName("GetContactLeads")
        .WithTags("Contact Leads")
        .WithSummary("Get all contact leads")
        .WithDescription(@"Retrieves all contact leads with NLP-based triage information. 
            Supports optional pagination via 'page' and 'pageSize' query parameters.
            Supports sorting via 'sortBy' (IntentScore, Sentiment, Email, DateCreated) and 'sortOrder' (Ascending, Descending).
            Supports filtering via:
            - 'sentiment' (High, Medium, Neutral, MediumLow, Low)
            - 'scoreMin' and 'scoreMax' (decimal values for intent score range)
            - 'dateFrom' and 'dateTo' (ISO date strings for created date range)")
        .Produces<IEnumerable<ContactLead>>(StatusCodes.Status200OK)
        .Produces<PaginatedResult<ContactLead>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);

        app.MapGet("/contact-leads/statistics", (IContactLeadsAppService contactLeadsAppService, IMemoryCache cache) =>
        {
            var statistics = cache.GetOrCreate(StatisticsCacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return contactLeadsAppService.GetContactLeadStatistics();
            });
            return statistics;
        })
        .WithName("GetContactLeadsStatistics")
        .WithTags("Contact Leads")
        .WithSummary("Get contact leads statistics")
        .WithDescription("Retrieves statistical data about contact leads including total count, distribution by intent level, and aggregate scoring metrics.")
        .Produces<ContactLeadStatistics>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
    }
}
