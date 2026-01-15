using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Application.Services.Interfaces;
using System.Web;
using Microsoft.Extensions.Caching.Memory;
using Lead_Triage_NLP.Domain.Models;
using Microsoft.Extensions.Configuration;

namespace Lead_Triage_NLP.Functions.Endpoints;

public class GetVocabulary
{
    private readonly IVocabularyAppService _vocabularyAppService;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private const string CacheKeyPrefix = "Vocabulary";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public GetVocabulary(
        IVocabularyAppService vocabularyAppService,
        IMemoryCache cache,
        IConfiguration configuration)
    {
        _vocabularyAppService = vocabularyAppService;
        _cache = cache;
        _configuration = configuration;
    }

    [Function("GetVocabulary")]
    public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "vocabulary")] HttpRequestData req)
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
        int defaultPageSize = _configuration.GetValue<int>("PaginationVocabulary:DefaultPageSize", 10);
        int maxPageSize = _configuration.GetValue<int>("PaginationVocabulary:MaxPageSize", 100);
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
            var paginatedVocabulary = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return _vocabularyAppService.GetVocabularyPaginated(page, pageSize, sortBy, sortOrder);
            });
            response.WriteAsJsonAsync(paginatedVocabulary);
        }
        else
        {
            var cacheKey = $"{CacheKeyPrefix}_All";
            var vocabulary = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return _vocabularyAppService.GetAllVocabularyTerms();
            });
            
            if (vocabulary == null)
            {
                response.WriteAsJsonAsync(Array.Empty<Vocabulary>());
            }
            else
            {
                response.WriteAsJsonAsync(vocabulary);
            }
        }

        return response;
    }
}