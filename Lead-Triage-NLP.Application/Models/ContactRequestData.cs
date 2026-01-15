using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.Application.Models;

public class ContactRequestData
{
    [JsonPropertyName("messages")]
    public ContactRequestItem[]? ContactRequests { get; set; }
}
