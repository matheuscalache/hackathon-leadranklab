using Lead_Triage_NLP.Domain.Entities;

namespace Lead_Triage_NLP.Domain.Repositories;

public interface IContactRequestsRepository
{
    ContactRequest[]? GetContactRequests();
}
