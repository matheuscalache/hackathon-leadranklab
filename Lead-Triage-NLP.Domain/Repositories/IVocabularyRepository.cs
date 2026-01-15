
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Domain.Models;

namespace Lead_Triage_NLP.Domain.Repositories;

public interface IVocabularyRepository
{
    List<Vocabulary> GetVocabulary();
    
    PaginatedResult<Vocabulary> GetVocabularyPaginated(
        int page = 1, 
        int pageSize = 10,
        VocabularySortBy sortBy = VocabularySortBy.Term,
        SortOrder sortOrder = SortOrder.Ascending);

    Task<VocabularyStatistics> GetVocabularyStatistics();
}