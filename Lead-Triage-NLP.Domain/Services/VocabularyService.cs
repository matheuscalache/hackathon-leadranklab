using Lead_Triage_NLP.Domain.Repositories;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Domain.Services;

public class VocabularyService : IVocabularyService
{
    private readonly IVocabularyRepository _vocabularyRepository;

    public VocabularyService(IVocabularyRepository vocabularyRepository)
    {
        _vocabularyRepository = vocabularyRepository;
    }

    public List<Vocabulary> LoadVocabulary()
    {
        return _vocabularyRepository.GetVocabulary();
    }

    public PaginatedResult<Vocabulary> GetVocabularyPaginated(
        int page = 1, 
        int pageSize = 10, 
        VocabularySortBy sortBy = VocabularySortBy.Term, 
        SortOrder sortOrder = SortOrder.Ascending)
    {
        return _vocabularyRepository.GetVocabularyPaginated(page, pageSize, sortBy, sortOrder);
    }

    public VocabularyStatistics GetVocabularyStatistics()
    {
        return _vocabularyRepository.GetVocabularyStatistics().Result;
    }
}
