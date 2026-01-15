using Lead_Triage_NLP.Domain.Entities;
using Lead_Triage_NLP.Domain.Repositories;
using Lead_Triage_NLP.Domain.Services.Interfaces;
using Lead_Triage_NLP.Domain.Models;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.ValueObjects;

namespace Lead_Triage_NLP.Domain.Services;

public class ContactLeadsService : IContactLeadsService
{
    private readonly IContactLeadsRepository _contactLeadsRepository;
    private readonly IVocabularyRepository _vocabularyRepository;
    private readonly INLP_TF_IDF_Service _nlpService;

    public ContactLeadsService(IContactLeadsRepository contactLeadsRepository, IVocabularyRepository vocabularyRepository, INLP_TF_IDF_Service nlpService)
    {
        _contactLeadsRepository = contactLeadsRepository;
        _vocabularyRepository = vocabularyRepository;
        _nlpService = nlpService;
    }

    public List<ContactLead> GetContactLeads()
    {
        return _contactLeadsRepository.GetContactLeads();
    }

    public PaginatedResult<ContactLead> GetContactLeadsPaginated(
        int page,
        int pageSize,
        ContactLeadSortBy sortBy,
        SortOrder sortOrder,
        ContactLeadFilters? filters = null)
    {
        return _contactLeadsRepository.GetContactLeadsPaginated(page, pageSize, sortBy, sortOrder, filters);
    }

    public ContactLeadStatistics GetContactLeadStatistics()
    {
        return _contactLeadsRepository.GetContactLeadStatistics().Result;
    }

    /// <summary>
    /// Enrich contact leads with identified tokens from the vocabulary
    /// </summary>
    /// <param name="contactLeads"></param>
    public void EnrichContactLeadsWithTerms(List<ContactLead> contactLeads)
    {
        var vocabulary = _vocabularyRepository.GetVocabulary();

        if (vocabulary == null)
            return;

        foreach (var lead in contactLeads)
        {
            lead.Terms = IdentifyTerms(lead.Message, vocabulary);
        }
    }

    /// <summary>
    /// Enrich contact leads with sentiment scores
    /// </summary>
    /// <param name="contactLeads"></param>
    public void EnrichContactLeadsWithSentimentScores(List<ContactLead> contactLeads)
    {
        var vocabulary = _vocabularyRepository.GetVocabulary();

        if (vocabulary == null)
            return;

        _nlpService.Calculate_TF_IDF_Scores(contactLeads);

        _nlpService.CalculateMessageRequestSentimentScores(contactLeads);
    }

    /// <summary>
    /// Update archive status of a contact lead by id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="isArchived"></param>
    /// <returns></returns>
    public async Task<bool> UpdateArchiveStatusAsync(Guid id, bool isArchived)
    {
        var result = await _contactLeadsRepository.UpdateArchiveStatusAsync(id, isArchived);

        //reprocess all the TF-IDF and sentiment scores after updating the archive status
        //this is necessary because archived leads should not be considered in the calculations
        //it only fetches contact leads that are not archived
        var openContactLeads = _contactLeadsRepository.GetContactLeads(new ContactLeadFilters { IsArchived = false });
        // EnrichContactLeadsWithTerms(contactLeads);
        EnrichContactLeadsWithSentimentScores(openContactLeads);

        // Update all open (non-archived) contact leads with the new scores in the database
        foreach (var lead in openContactLeads)
        {
            await _contactLeadsRepository.UpdateContactLeadAsync(lead);
        }

        //fetch archived contact leads to erase their sentiment scores
        //and erase (null) the sentiment scores of all archived leads
        var archivedContactLeads = _contactLeadsRepository.GetContactLeads(new ContactLeadFilters { IsArchived = true });
        EraseSentimentScores(archivedContactLeads);

        // Update all archived contact leads with the no scores nor sentiments in the database
        foreach (var lead in archivedContactLeads)
        {
            await _contactLeadsRepository.UpdateContactLeadAsync(lead);
        }

        return result;
    }

    /// <summary>
    /// Erase sentiment scores for archived contact leads
    /// </summary>
    /// <param name="archivedContactLeads"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void EraseSentimentScores(List<ContactLead> archivedContactLeads)
    {
        _nlpService.EraseSentimentScores(archivedContactLeads);
    }

    /// <summary>
    /// Identify tokens in the message based on the vocabulary
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    private List<MessageTerm> IdentifyTerms(string message, List<Vocabulary> vocabulary)
    {
        var terms = new List<MessageTerm>();

        // Identify terms in the message that exists in the vocabulary
        // Check if each term from the vocabulary exists in the message
        // If they exist, remove the identified term from the message
        foreach (var vocabularyItem in vocabulary)
        {
            if (message.Contains(vocabularyItem.Term, StringComparison.OrdinalIgnoreCase))
            {
                message = message.Remove(message.IndexOf(vocabularyItem.Term, StringComparison.OrdinalIgnoreCase), vocabularyItem.Term.Length);

                terms.Add(new MessageTerm
                {
                    Term = vocabularyItem.Term,
                    TermIntent = vocabularyItem.Intent,
                    IsVocabularyTerm = true
                });
            }
        }

        // With the remaining words in the message
        var remainingWords = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        // Remove comas and periods
        remainingWords = remainingWords.Select(w => w.Trim(',', '.')).ToArray();
        // Remove question marks and exclamation marks
        remainingWords = remainingWords.Select(w => w.Trim('?', '!')).ToArray();
        // Remove NLP stop words (function words)
        remainingWords = RemoveNLPStopWords(remainingWords);
        // Remove duplicated words
        // remainingWords = remainingWords.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        // Remove empty words
        remainingWords = remainingWords.Where(w => !string.IsNullOrWhiteSpace(w)).ToArray();
        // Identify each word as Neutral terms
        foreach (var word in remainingWords)
        {
            terms.Add(new MessageTerm
            {
                Term = word,
                TermIntent = new TermIntent { Weight = 0 },
                IsVocabularyTerm = false
            });
        }

        return terms;
    }

    private string[] RemoveNLPStopWords(string[] words)
    {
        // Common English stop words (function words)
        var stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Personal pronouns
            "i", "you", "he", "she", "it", "we", "they", "me", "him", "her", "us", "them",
            // Possessive pronouns/determiners
            "my", "your", "his", "her", "its", "our", "their", "mine", "yours", "hers", "ours", "theirs",
            // Articles
            "a", "an", "the",
            // Prepositions
            "in", "on", "at", "to", "from", "with", "by", "for", "of", "about", "as", "into",
            "through", "during", "before", "after", "above", "below", "between", "under", "over",
            // Conjunctions
            "and", "or", "but", "so", "yet", "nor", "because", "although", "while", "if", "unless",
            // Auxiliary/Modal verbs
            "is", "am", "are", "was", "were", "be", "been", "being",
            "have", "has", "had", "having",
            "do", "does", "did", "doing",
            "can", "could", "will", "would", "should", "shall", "may", "might", "must",
            // Demonstratives
            "this", "that", "these", "those",
            // Question words
            "what", "when", "where", "who", "whom", "whose", "which", "why", "how",
            // Common adverbs
            "very", "just", "really", "too", "also", "only", "quite", "rather", "then", "there",
            // Other common function words
            "not", "no", "yes", "all", "some", "any", "each", "every", "both", "few", "more", "most",
            "other", "such", "than", "out", "up", "down"
        };

        return words.Where(word => !stopWords.Contains(word)).ToArray();
    }
}
