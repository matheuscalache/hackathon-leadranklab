using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Application.Services.Interfaces;

public interface IContactLeadsAppService
{
    List<ContactLead> GetContactLeads();
    
    PaginatedResult<ContactLead> GetContactLeadsPaginated(
        int page, 
        int pageSize, 
        ContactLeadSortBy sortBy, 
        SortOrder sortOrder, 
        ContactLeadFilters? filters = null);

    ContactLeadStatistics GetContactLeadStatistics();

    Task<bool> UpdateArchiveStatusAsync(Guid id, bool isArchived);
}