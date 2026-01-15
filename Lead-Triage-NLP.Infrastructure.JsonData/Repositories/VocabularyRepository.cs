// using System.Text.Json;
// using Lead_Triage_NLP.Application.Mappers;
// using Lead_Triage_NLP.Application.Models;
// using Lead_Triage_NLP.Domain.Repositories;
// using Lead_Triage_NLP.Entities;

// namespace Lead_Triage_NLP.Infrastructure.JsonData.Repositories;

// public class VocabularyRepository : IVocabularyRepository
// {
//     public Vocabulary[]? LoadVocabulary()
//     {
//         var vocabularyPath = Path.Combine(AppContext.BaseDirectory, "Data", "vocabulary.json");
//         var vocabularyJson = File.ReadAllText(vocabularyPath);
//         var vocabularyData = JsonSerializer.Deserialize<VocabularyData>(vocabularyJson);
//         var vocabulary = VocabularyMapper.MapToVocabulary(vocabularyData);

//         return vocabulary;
//     }
// }

