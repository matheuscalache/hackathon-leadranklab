using Newtonsoft.Json;

namespace Lead_Triage_NLP.Infrastructure.CosmosDb.Models;

public class VocabularyCosmosDbModel
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("term")]
    public string Term { get; set; } = string.Empty;

    [JsonProperty("weight")]
    public double Weight { get; set; }
}
