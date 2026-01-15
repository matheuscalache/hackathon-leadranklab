using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.API.Models;

/// <summary>
/// API response model for contact requests with JSON-friendly property names
/// </summary>
public class ContactRequestResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("sentiment")]
    public int Sentiment { get; set; }

    [JsonPropertyName("sentimentDisplay")]
    public string SentimentDisplay { get; set; } = string.Empty;

    [JsonPropertyName("intentScore")]
    public double IntentScore { get; set; }

    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; }

    [JsonPropertyName("terms")]
    public List<TermResponse> Terms { get; set; } = new();
}
