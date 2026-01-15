using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Entities;

namespace Lead_Triage_NLP.Domain.Mappers;

public static class ContactLeadDomainMapper
{
    /// <summary>
    /// Converts a ContactRequest to a ContactLead
    /// </summary>
    /// <param name="contactRequest">The contact request to convert</param>
    /// <returns>A new ContactLead instance with data from the ContactRequest</returns>
    public static ContactLead ToContactLead(ContactRequest contactRequest)
    {
        return new ContactLead
        {
            Id = contactRequest.Id,
            Message = contactRequest.Message,
            Email = contactRequest.Email,
            PhoneNumber = contactRequest.PhoneNumber,
            DateCreated = contactRequest.DateCreated,
            Terms = new List<MessageTerm>(),
            Sentiment = MessageSentiment.Neutral,
            IntentScore = 0.0,
            IsArchived = false,
            DateArchived = null
        };
    }

    /// <summary>
    /// Converts multiple ContactRequests to ContactLeads
    /// </summary>
    /// <param name="contactRequests">The contact requests to convert</param>
    /// <returns>A list of ContactLead instances</returns>
    public static List<ContactLead> ToContactLeads(List<ContactRequest> contactRequests)
    {
        if (contactRequests == null)
            return new List<ContactLead>();

        return contactRequests.Select(ToContactLead).ToList();
    }
}
