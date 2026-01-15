using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Infrastructure.CosmosDb.Models;
using Lead_Triage_NLP.ValueObjects;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Mappers;

public static class VocabularyMapper
{
    public static Vocabulary ToEntity(VocabularyCosmosDbModel model)
    {
        return new Vocabulary
        {
            Id = Guid.Parse(model.Id),
            Term = model.Term,
            Intent = new TermIntent
            {
                Weight = model.Weight
            }
        };
    }

    public static VocabularyCosmosDbModel ToModel(Vocabulary entity)
    {
        return new VocabularyCosmosDbModel
        {
            Id = entity.Id.ToString(),
            Term = entity.Term,
            Weight = entity.Intent.Weight
        };
    }
}
