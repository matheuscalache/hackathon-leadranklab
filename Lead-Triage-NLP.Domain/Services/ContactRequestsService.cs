using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Repositories;
using Lead_Triage_NLP.Domain.Services.Interfaces;

namespace Lead_Triage_NLP.Domain.Services;

public class ContactRequestsService : IContactRequestsService
{
    private readonly IContactRequestsRepository _contactRequestsRepository;

    public ContactRequestsService(IContactRequestsRepository contactRequestsRepository)
    {
        _contactRequestsRepository = contactRequestsRepository;
    }

    public ContactRequest[]? GetContactRequests()
    {
        return _contactRequestsRepository.GetContactRequests();
    }
}
