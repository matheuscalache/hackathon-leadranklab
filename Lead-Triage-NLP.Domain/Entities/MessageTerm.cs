using Lead_Triage_NLP.ValueObjects;

namespace Lead_Triage_NLP.Domain.Entities;

public class MessageTerm
{
    public string Term { get; set; } = string.Empty;
    public double TermFrequency { get; set; } = 0.0;
    public double InverseDocumentFrequency { get; set; } = 0.0;
    public double TF_IDF_Score { get; set; } = 0.0;
    public TermIntent TermIntent { get; set; } = new();
    public bool IsVocabularyTerm { get; set; } = false;
    public double SentimentScore
    {
        get
        {
            return TF_IDF_Score * TermIntent.Weight;
        }
    }


    public override string ToString()
    {
        return $"{Term} (Intent: {TermIntent}, TF: {TermFrequency}, IDF: {InverseDocumentFrequency}, TF-IDF: {TF_IDF_Score})";
    }
}