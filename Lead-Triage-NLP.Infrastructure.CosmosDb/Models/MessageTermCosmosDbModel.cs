using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Models;

public class MessageTermCosmosDbModel
{
    [JsonPropertyName("term")]
    public string Term { get; set; } = string.Empty;
    
    [JsonPropertyName("termFrequency")]
    public double TermFrequency { get; set; } = 0.0;
    
    [JsonPropertyName("inverseDocumentFrequency")]
    public double InverseDocumentFrequency { get; set; } = 0.0;
    
    [JsonPropertyName("tfIdfScore")]
    public double TfIdfScore { get; set; } = 0.0;
    
    [JsonPropertyName("termIntent")]
    public TermIntentCosmosDbModel TermIntent { get; set; } = new();
    
    [JsonPropertyName("isVocabularyTerm")]
    public bool IsVocabularyTerm { get; set; } = false;
    
    [JsonPropertyName("sentimentScore")]
    public double SentimentScore { get; set; } = 0.0;
}
