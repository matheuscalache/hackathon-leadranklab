using Lead_Triage_NLP.Application.Models;
using Lead_Triage_NLP.Domain.Entities;

namespace Lead_Triage_NLP.Application.Mappers;

public class ContactRequestAppMapper
{
    public static ContactLead[]? MapToContactRequests(ContactRequestData? contactRequestsData)
    {
        if (contactRequestsData?.ContactRequests == null)
            return Array.Empty<ContactLead>();

        return contactRequestsData.ContactRequests.Select(cr => CreateContactRequest(cr)).ToArray();
    }

    private static ContactLead CreateContactRequest(ContactRequestItem cr)
    {
        return new ContactLead
        {
            Id = cr.Id,
            Email = cr.Email,
            Message = cr.Message,
            DateCreated = cr.DateCreated
        };
    }
}