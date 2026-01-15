using Lead_Triage_NLP.Application.Services.Interfaces;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Application.Services;

public class VocabularyAppService : IVocabularyAppService
{
    private readonly IVocabularyService _vocabularyService;

    public VocabularyAppService(IVocabularyService vocabularyService)
    {
        _vocabularyService = vocabularyService;
    }

    public List<Vocabulary> GetAllVocabularyTerms()
    {
        return _vocabularyService.LoadVocabulary()?.ToList() ?? new List<Vocabulary>();
    }

    public PaginatedResult<Vocabulary> GetVocabularyPaginated(
        int page = 1, 
        int pageSize = 10, 
        VocabularySortBy sortBy = VocabularySortBy.Term, 
        SortOrder sortOrder = SortOrder.Ascending)
    {
        return _vocabularyService.GetVocabularyPaginated(page, pageSize, sortBy, sortOrder);
    }

    public VocabularyStatistics GetVocabularyStatistics()
    {
        return _vocabularyService.GetVocabularyStatistics();
    }
}
