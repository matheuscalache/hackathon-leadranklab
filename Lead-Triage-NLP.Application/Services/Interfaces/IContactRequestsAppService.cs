using Lead_Triage_NLP.Domain.Entities;

namespace Lead_Triage_NLP.Application.Services.Interfaces;

public interface IContactRequestsAppService
{
    List<ContactRequest> GetContactRequests();
}
