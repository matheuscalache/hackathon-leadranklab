using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Domain.Services.Interfaces;

public interface IContactLeadsService
{
    List<ContactLead> GetContactLeads();

    PaginatedResult<ContactLead> GetContactLeadsPaginated(
        int page, 
        int pageSize, 
        ContactLeadSortBy sortBy, 
        SortOrder sortOrder, 
        ContactLeadFilters? filters = null);

    ContactLeadStatistics GetContactLeadStatistics();

    void EnrichContactLeadsWithTerms(List<ContactLead> contactLeads);
    
    void EnrichContactLeadsWithSentimentScores(List<ContactLead> contactLeads);

    Task<bool> UpdateArchiveStatusAsync(Guid id, bool isArchived);
}