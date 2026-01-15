namespace Lead_Triage_NLP.Domain.Models;

public class VocabularyStatistics
{
    public int TotalTerms { get; set; }
    public int SuperIntent { get; set; }
    public int Intent { get; set; }
    public int Neutral { get; set; }
    public int Negative { get; set; }
    public int SuperNegative { get; set; }
}
