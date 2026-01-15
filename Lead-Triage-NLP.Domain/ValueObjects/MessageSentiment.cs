using Lead_Triage_NLP.Shared.Attributes;

namespace Lead_Triage_NLP.Entities;

public enum MessageSentiment
{
    [DisplayText("High Sentiment")]
    High,
    [DisplayText("Medium Sentiment")]
    Medium,
    [DisplayText("Neutral Sentiment")]
    Neutral,
    [DisplayText("Medium Low Sentiment")]
    MediumLow,
    [DisplayText("Low Sentiment")]
    Low
}