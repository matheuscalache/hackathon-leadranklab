using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Services.Interfaces;

namespace Lead_Triage_NLP.Application.Services;

public class ContactRequestsAppService : IContactRequestsAppService
{
    private readonly IContactRequestsService _contactRequestService;

    public ContactRequestsAppService(IContactRequestsService contactRequestService)
    {
        _contactRequestService = contactRequestService;
    }

    public List<ContactRequest> GetContactRequests()
    {
        var contactRequests = _contactRequestService.GetContactRequests();

        if (contactRequests == null)
        {
            return new List<ContactRequest>();
        }

        return contactRequests.ToList();
    }

    // public List<ContactRequest> GetEnrichedContactRequests()
    // {
    //     var contactRequests = _contactRequestService.LoadContactRequests();

    //     if (contactRequests == null)
    //     {
    //         return new List<ContactRequest>();
    //     }

    //     _contactRequestService.EnrichContactRequestsWithTerms(contactRequests);
    //     _contactRequestService.EnrichContactLeadsWithSentimentScores(contactRequests);

    //     return contactRequests.ToList();
    // }
}
