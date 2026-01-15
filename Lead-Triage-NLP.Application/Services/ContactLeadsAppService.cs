using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Application.Services;

public class ContactLeadsAppService : IContactLeadsAppService
{
    private readonly IContactLeadsService _contactLeadService;

    public ContactLeadsAppService(IContactLeadsService contactLeadService)
    {
        _contactLeadService = contactLeadService;
    }

    /// <summary>
    /// Get all contact leads
    /// </summary>
    /// <returns></returns>
    public List<ContactLead> GetContactLeads()
    {
        var contactLeads = _contactLeadService.GetContactLeads();

        if (contactLeads == null)
        {
            return new List<ContactLead>();
        }

        return contactLeads.ToList();
    }

    /// <summary>
    /// Get paginated contact leads
    /// </summary>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <param name="sortBy"></param>
    /// <param name="sortOrder"></param>
    /// <param name="filters"></param>
    /// <returns></returns>
    public PaginatedResult<ContactLead> GetContactLeadsPaginated(
        int page,
        int pageSize,
        ContactLeadSortBy sortBy,
        SortOrder sortOrder,
        ContactLeadFilters? filters = null)
    {
        return _contactLeadService.GetContactLeadsPaginated(page, pageSize, sortBy, sortOrder, filters);
    }

    /// <summary>
    /// Get contact lead statistics
    /// </summary>
    /// <returns></returns>
    public ContactLeadStatistics GetContactLeadStatistics()
    {
        return _contactLeadService.GetContactLeadStatistics();
    }

    /// <summary>
    /// Update archive status of a contact lead
    /// </summary>
    /// <param name="id"></param>
    /// <param name="isArchived"></param>
    /// <returns></returns>
    public async Task<bool> UpdateArchiveStatusAsync(Guid id, bool isArchived)
    {
        return await _contactLeadService.UpdateArchiveStatusAsync(id, isArchived);
    }
}
