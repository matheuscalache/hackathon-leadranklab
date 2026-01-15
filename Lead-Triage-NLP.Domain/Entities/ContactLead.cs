using System.Reflection;
using Lead_Triage_NLP.Entities;
using Lead_Triage_NLP.Shared.Attributes;

namespace Lead_Triage_NLP.Domain.Entities;

public class ContactLead
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Message { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public List<MessageTerm> Terms { get; set; } = new List<MessageTerm>();
    public MessageSentiment? Sentiment { get; set; } = MessageSentiment.Neutral;
    public double? IntentScore { get; set; } = 0.0;
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public bool IsArchived { get; set; } = false;
    public DateTime? DateArchived { get; set; } = null;

    public string SentimentDisplay
    {
        get => GetSentimentDisplay(Sentiment);
    }

    private static string GetSentimentDisplay(MessageSentiment? sentiment)
    {
        if (sentiment == null)
            return "N/A";
            
        var field = sentiment.GetType().GetField(sentiment.ToString()!);
        var attribute = field?.GetCustomAttribute<DisplayTextAttribute>();
        return attribute?.Text ?? sentiment.ToString() ?? "Unknown";
    }

    public override string ToString()
    {
        return $"{Email} - {Message} - Sentiment: {Sentiment}/{SentimentDisplay} - Intent Level: {IntentScore}";
    }
}
