using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace Lead_Triage_NLP.API.Endpoints;

public static class ContactRequestEndpoints
{
    private const string CacheKeyPrefix = "ContactRequests";
    private const string StatisticsCacheKey = "ContactRequestStatistics";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public static void MapContactRequestEndpoints(this WebApplication app)
    {
        app.MapGet("/contact-requests", (IContactRequestsAppService contactRequestsAppService, IMemoryCache cache) =>
        {
            var cacheKey = $"{CacheKeyPrefix}_All";
            var contactRequests = cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                return contactRequestsAppService.GetContactRequests();
            });
            return contactRequests;
        })
        .WithName("GetContactRequests")
        .WithTags("Contact Requests")
        .WithSummary("Get all contact requests")
        .WithDescription("Retrieves all contact requests with their original data.")
        .Produces<IEnumerable<ContactLead>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status500InternalServerError);
    }
}
