using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Models;
using Lead_Triage_NLP.ValueObjects;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Mappers;

public static class ContactLeadDbMapper
{
    public static ContactLead ToDomainEntity(ContactLeadCosmosDbModel model)
    {
        return new ContactLead
        {
            Id = Guid.Parse(model.Id),
            Message = model.Message,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            Terms = model.Terms.Select(ToMessageTermEntity).ToList(),
            Sentiment = model.Sentiment.HasValue ? (MessageSentiment?)model.Sentiment.Value : null,
            IntentScore = model.IntentScore,
            DateCreated = model.DateCreated,
            IsArchived = model.IsArchived,
            DateArchived = model.DateArchived
        };
    }

    public static ContactLeadCosmosDbModel ToCosmosDbModel(ContactLead entity)
    {
        return new ContactLeadCosmosDbModel
        {
            Id = entity.Id.ToString(),
            Message = entity.Message,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Terms = entity.Terms.Select(ToMessageTermModel).ToList(),
            Sentiment = (int?)entity.Sentiment,
            IntentScore = entity.IntentScore,
            DateCreated = entity.DateCreated,
            IsArchived = entity.IsArchived,
            DateArchived = entity.DateArchived
        };
    }

    private static MessageTerm ToMessageTermEntity(MessageTermCosmosDbModel model)
    {
        return new MessageTerm
        {
            Term = model.Term,
            TermFrequency = model.TermFrequency,
            InverseDocumentFrequency = model.InverseDocumentFrequency,
            TF_IDF_Score = model.TfIdfScore,
            TermIntent = new TermIntent
            {
                Weight = model.TermIntent.Weight
            },
            IsVocabularyTerm = model.IsVocabularyTerm
        };
    }

    private static MessageTermCosmosDbModel ToMessageTermModel(MessageTerm entity)
    {
        return new MessageTermCosmosDbModel
        {
            Term = entity.Term,
            TermFrequency = entity.TermFrequency,
            InverseDocumentFrequency = entity.InverseDocumentFrequency,
            TfIdfScore = entity.TF_IDF_Score,
            TermIntent = new TermIntentCosmosDbModel
            {
                Weight = entity.TermIntent.Weight
            },
            IsVocabularyTerm = entity.IsVocabularyTerm,
            SentimentScore = entity.SentimentScore
        };
    }
}
