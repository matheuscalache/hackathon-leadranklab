using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Models;

public class ContactLeadCosmosDbModel
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    
    [JsonPropertyName("phoneNumber")]
    public string PhoneNumber { get; set; } = string.Empty;
    
    [JsonPropertyName("terms")]
    public List<MessageTermCosmosDbModel> Terms { get; set; } = new();
    
    [JsonPropertyName("sentiment")]
    public int? Sentiment { get; set; } = 2; // Neutral
    
    [JsonPropertyName("intentScore")]
    public double? IntentScore { get; set; } = 0.0;
    
    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("isArchived")]
    public bool IsArchived { get; set; } = false;

    [JsonPropertyName("dateArchived")]
    public DateTime? DateArchived { get; set; } = null;
}
