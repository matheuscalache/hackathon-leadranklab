using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.Application.Models;

public class VocabularyItem
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("term")]
    public string Term { get; set; } = string.Empty;

    [JsonPropertyName("weight")]
    public double Weight { get; set; }
}
