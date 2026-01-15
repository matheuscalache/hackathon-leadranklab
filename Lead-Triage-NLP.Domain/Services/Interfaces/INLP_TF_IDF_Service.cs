using Lead_Triage_NLP.Domain.Entities;

namespace Lead_Triage_NLP.Domain.Services.Interfaces;

public interface INLP_TF_IDF_Service
{
    void Calculate_TF_IDF_Scores(List<ContactLead> contactLeads);
    void CalculateMessageRequestSentimentScores(List<ContactLead> contactLeads);
    void EraseSentimentScores(List<ContactLead> archivedContactLeads);
}