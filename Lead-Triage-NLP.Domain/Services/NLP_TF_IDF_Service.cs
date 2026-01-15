using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Entities;

namespace Lead_Triage_NLP.Domain.Services;

public class NLP_TF_IDF_Service : INLP_TF_IDF_Service
{
    public void Calculate_TF_IDF_Scores(List<ContactLead> contactLeads)
    {
        CalculateTermFrequencies(contactLeads);
        CalculateInverseDocumentFrequencies(contactLeads);
        CalculateTFIDFScores(contactLeads);
    }

    /// <summary>
    /// Identify terms in a message based on the provided vocabulary
    /// </summary>
    /// <param name="contactLeads"></param>
    public void CalculateMessageRequestSentimentScores(List<ContactLead> contactLeads)
    {
        var allIntentScores = new List<double>();
        foreach (var lead in contactLeads)
        {
            double intentScore = lead.Terms.Sum(t => t.TermIntent.Weight * t.TF_IDF_Score) * 100;

            lead.IntentScore = intentScore;
            allIntentScores.Add(intentScore);
            lead.Sentiment = CalculateMessageRequestSentimentScores(intentScore);
        }
    }

    /// <summary>
    /// Calculate sentiment based on intent score
    /// </summary>
    /// <param name="intentScore"></param>
    /// <returns></returns>
    private MessageSentiment CalculateMessageRequestSentimentScores(double intentScore)
    {
        if (intentScore >= 20)
            return MessageSentiment.High;
        else if (intentScore >= 10)
            return MessageSentiment.Medium;
        else if (intentScore >= 0)
            return MessageSentiment.Neutral;
        else if (intentScore >= -30)
            return MessageSentiment.MediumLow;
        else
            return MessageSentiment.Low;
    }

    /// <summary>
    /// Calculates TF-IDF scores for each term in the contact requests.
    /// "TF-IDF" (𝑤,𝑠)=("TF" (𝑤,𝑠)) × ("IDF" (𝑤))
    /// "TF-IDF" (𝑤,𝑠)=("number of repetitions of " 𝑤" in " 𝑠)/("number of words in " 𝑠) × log⁡("number of sentences" /("number of sentences containing " 𝑤))
    /// </summary>
    /// <param name="contactLeads"></param>
    private void CalculateTFIDFScores(List<ContactLead> contactLeads)
    {
        foreach (var lead in contactLeads)
        {
            foreach (var term in lead.Terms)
            {
                // Calculate TF-IDF score for each term in the contact request
                term.TF_IDF_Score = term.TermFrequency * term.InverseDocumentFrequency;
            }
        }
    }

    /// <summary>
    /// Calculates inverse document frequencies (IDF) for each term in the vocabulary.
    /// "IDF" (𝑤)=log⁡("number of sentences" /("number of sentences containing " 𝑤))=log⁡(𝑁/"df" (𝑤) )
    /// </summary>
    /// <param name="contactRequests"></param>
    /// <param name="vocabulary"></param>
    private void CalculateInverseDocumentFrequencies(List<ContactLead> contactLeads)
    {
        int totalLeads = contactLeads.Count;

        foreach (var lead in contactLeads)
        {
            foreach (var term in lead.Terms)
            {
                // Calculate document frequency for each term in the contact request
                int leadsWithTerm = contactLeads.Count(r =>
                    r.Terms.Any(t => t.Term.Equals(term.Term, StringComparison.OrdinalIgnoreCase))
                );

                // Apply smoothing to avoid division by zero
                double idf = Math.Log((double)(totalLeads + 1) / (leadsWithTerm + 1)) + 1;

                term.InverseDocumentFrequency = idf;
            }
        }
    }

    /// <summary>
    /// Calculates term frequencies (TF) for each term in the contact leads.
    /// "TF" (𝑤,𝑠)=("number of repetitions of " 𝑤" in " 𝑠)/("number of words in " 𝑠)
    /// </summary>
    /// <param name="contactLeads"></param>
    private void CalculateTermFrequencies(List<ContactLead> contactLeads)
    {
        foreach (var lead in contactLeads)
        {
            foreach (var term in lead.Terms)
            {
                // Calculate term frequency for each term in the contact request
                int termCount = lead.Terms.Count(t => t.Term.Equals(term.Term, StringComparison.OrdinalIgnoreCase));
                int totalTerms = lead.Terms.Count;

                term.TermFrequency = (double)termCount / totalTerms;
            }
        }
    }

    public void EraseSentimentScores(List<ContactLead> archivedContactLeads)
    {
        foreach (var lead in archivedContactLeads)
        {
            lead.IntentScore = null;
            lead.Sentiment = null;
        }
    }
}
