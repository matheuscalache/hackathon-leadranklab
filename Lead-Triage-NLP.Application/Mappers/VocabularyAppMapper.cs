using Lead_Triage_NLP.Application.Models;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.ValueObjects;

namespace Lead_Triage_NLP.Application.Mappers;

public static class VocabularyAppMapper
{
    public static Vocabulary[] MapToVocabulary(VocabularyData? vocabularyData)
    {
        if (vocabularyData?.Vocabulary == null)
            return Array.Empty<Vocabulary>();

        return vocabularyData.Vocabulary.Select(v => CreateVocabulary(v)).ToArray();
    }

    private static Vocabulary CreateVocabulary(VocabularyItem v)
    {
        return new Vocabulary
        {
            Id = v.Id,
            Term = v.Term,
            Intent = new TermIntent { Weight = v.Weight }
        };
    }
}
