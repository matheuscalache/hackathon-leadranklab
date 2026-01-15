using Lead_Triage_NLP.Domain.Entities;

namespace Lead_Triage_NLP.Domain.Services.Interfaces;

public interface IContactRequestsService
{
    ContactRequest[]? GetContactRequests();
}
