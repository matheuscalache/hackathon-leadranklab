using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Domain.Repositories;

public interface IContactLeadsRepository
{
    List<ContactLead> GetContactLeads(ContactLeadFilters? filters = null);

    PaginatedResult<ContactLead> GetContactLeadsPaginated(
        int page = 1,
        int pageSize = 10,
        ContactLeadSortBy sortBy = ContactLeadSortBy.IntentScore,
        SortOrder sortOrder = SortOrder.Descending,
        ContactLeadFilters? filters = null);

    Task<ContactLeadStatistics> GetContactLeadStatistics();

    Task<bool> UpdateArchiveStatusAsync(Guid id, bool isArchived);
    
    Task<bool> UpdateContactLeadAsync(ContactLead contactLead);
}
