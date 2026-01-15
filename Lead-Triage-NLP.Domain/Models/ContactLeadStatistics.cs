namespace Lead_Triage_NLP.Domain.Models;

public class ContactLeadStatistics
{
    public int TotalLeads { get; set; }
    public int HighSentiment { get; set; }
    public int MediumSentiment { get; set; }
    public int NeutralSentiment { get; set; }
    public int MediumLowSentiment { get; set; }
    public int LowSentiment { get; set; }
    public double AverageIntentScore { get; set; }
}
