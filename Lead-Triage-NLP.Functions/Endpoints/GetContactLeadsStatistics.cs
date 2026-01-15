using Lead_Triage_NLP.Application.Services.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Caching.Memory;

namespace Lead_Triage_NLP.Functions.Endpoints;

public class GetContactLeadsStatistics
{
    private readonly IContactLeadsAppService _contactLeadAppService;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "ContactLeadStatistics";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public GetContactLeadsStatistics(
        IContactLeadsAppService contactLeadAppService,
        IMemoryCache cache)
    {
        _contactLeadAppService = contactLeadAppService;
        _cache = cache;
    }

    [Function("GetContactLeadsStatistics")]
    public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "contact-leads/statistics")] HttpRequestData req)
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

        // Try to get from cache, or compute and cache if not present
        var statistics = _cache.GetOrCreate(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return _contactLeadAppService.GetContactLeadStatistics();
        });

        response.WriteAsJsonAsync(statistics);
        return response;
    }
}
