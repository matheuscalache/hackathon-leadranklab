using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Application.Services.Interfaces;
using System.Web;
using Microsoft.Extensions.Caching.Memory;
using Lead_Triage_NLP.Domain.Models;
using Microsoft.Extensions.Configuration;
using Lead_Triage_NLP.Entities;
using System.Globalization;

namespace Lead_Triage_NLP.Functions.Endpoints;

public class GetContactLeads
{
    private readonly IContactLeadsAppService _contactLeadAppService;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private const string CacheKeyPrefix = "ContactLeads";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public GetContactLeads(
        IContactLeadsAppService contactLeadAppService,
        IMemoryCache cache,
        IConfiguration configuration)
    {
        _contactLeadAppService = contactLeadAppService;
        _cache = cache;
        _configuration = configuration;
    }

    [Function("GetContactLeads")]
    public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "contact-leads")] HttpRequestData req)
    {
        var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
        response.Headers.Add("Access-Control-Allow-Origin", "*");
        response.Headers.Add("Access-Control-Allow-Methods", "GET, OPTIONS");
        response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");

        // Handle OPTIONS preflight request
        if (req.Method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            return response;
        }

        // Parse query parameters for pagination
        var query = HttpUtility.ParseQueryString(req.Url.Query);
        var pageParam = query["page"];
        var pageSizeParam = query["pageSize"];
        var sortByParam = query["sortBy"];
        var sortOrderParam = query["sortOrder"];

        int page = 1;
        int defaultPageSize = _configuration.GetValue<int>("PaginationContactLeads:DefaultPageSize", 10);
        int maxPageSize = _configuration.GetValue<int>("PaginationContactLeads:MaxPageSize", 100);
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

        // Parse filter parameters
        var sentimentParam = query["sentiment"];
        var scoreMinParam = query["scoreMin"];
        var scoreMaxParam = query["scoreMax"];
        var dateFromParam = query["dateFrom"];
        var dateToParam = query["dateTo"];
        var isArchivedParam = query["isArchived"];

        // Build filters
        ContactLeadFilters? filters = null;
        var hasFilters = !string.IsNullOrEmpty(sentimentParam) || 
                       !string.IsNullOrEmpty(scoreMinParam) || 
                       !string.IsNullOrEmpty(scoreMaxParam) || 
                       !string.IsNullOrEmpty(dateFromParam) || 
                       !string.IsNullOrEmpty(dateToParam) ||
                       !string.IsNullOrEmpty(isArchivedParam);
        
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

            if (!string.IsNullOrEmpty(isArchivedParam) && bool.TryParse(isArchivedParam, out var parsedIsArchived))
            {
                filters.IsArchived = parsedIsArchived;
            }
        }
        
        InvalidateContactLeadsCache();

        // Use pagination if page parameter is provided, otherwise return all
        if (!string.IsNullOrEmpty(pageParam))
        {
            var filterKey = hasFilters ? $"_{filters?.Sentiment}_{filters?.ScoreMin}_{filters?.ScoreMax}_{filters?.DateFrom}_{filters?.DateTo}_{filters?.IsArchived}" : "";
            var cacheKey = $"{CacheKeyPrefix}_Page_{page}_{pageSize}_{sortBy}_{sortOrder}{filterKey}";
            var paginatedContactLeads = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return _contactLeadAppService.GetContactLeadsPaginated(page, pageSize, sortBy, sortOrder, filters);
            });
            response.WriteAsJsonAsync(paginatedContactLeads);
        }
        else
        {
            var filterKey = hasFilters ? $"_{filters?.Sentiment}_{filters?.ScoreMin}_{filters?.ScoreMax}_{filters?.DateFrom}_{filters?.DateTo}_{filters?.IsArchived}" : "";
            var cacheKey = $"{CacheKeyPrefix}_All{filterKey}";
            var contactLeads = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return _contactLeadAppService.GetContactLeads();
            });

            if (contactLeads == null)
            {
                response.WriteAsJsonAsync(Array.Empty<ContactLead>());
            }
            else
            {
                response.WriteAsJsonAsync(contactLeads);
            }
        }

        return response;
    }

    private void InvalidateContactLeadsCache()
    {
        // Clear all cache entries by compacting the cache
        // This is a workaround since IMemoryCache doesn't have a Clear method
        if (_cache is MemoryCache memoryCache)
        {
            memoryCache.Compact(1.0); // Remove 100% of cache entries
        }
        else
        {
            // Fallback: just remove the "All" cache entry
            _cache.Remove($"{CacheKeyPrefix}_All");
        }
    }
}
