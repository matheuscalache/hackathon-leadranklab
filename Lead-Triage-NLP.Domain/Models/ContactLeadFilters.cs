using Lead_Triage_NLP.Entities;

namespace Lead_Triage_NLP.Domain.Models;

public class ContactLeadFilters
{
    public MessageSentiment? Sentiment { get; set; }
    public double? ScoreMin { get; set; }
    public double? ScoreMax { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public bool? IsArchived { get; set; }
}
