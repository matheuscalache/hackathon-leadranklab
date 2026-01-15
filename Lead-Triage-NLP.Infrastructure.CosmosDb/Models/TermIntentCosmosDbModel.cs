using System.Text.Json.Serialization;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Models;

public class TermIntentCosmosDbModel
{
    [JsonPropertyName("weight")]
    public double Weight { get; set; }
}
