using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.Application.Models;

public class VocabularyData
{
    [JsonPropertyName("vocabulary")]
    public List<VocabularyItem> Vocabulary { get; set; } = new();
}
