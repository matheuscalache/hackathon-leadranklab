using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.API.Models;

/// <summary>
/// API response model for terms with JSON-friendly property names
/// </summary>
public class TermResponse
{
    [JsonPropertyName("word")]
    public string Word { get; set; } = string.Empty;

    [JsonPropertyName("termFrequency")]
    public double TermFrequency { get; set; }

    [JsonPropertyName("inverseDocumentFrequency")]
    public double InverseDocumentFrequency { get; set; }

    [JsonPropertyName("tfIdfScore")]
    public double TfIdfScore { get; set; }

    [JsonPropertyName("sentimentScore")]
    public double SentimentScore { get; set; }
}
