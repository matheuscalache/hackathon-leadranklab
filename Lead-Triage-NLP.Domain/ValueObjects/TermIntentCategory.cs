using Lead_Triage_NLP.Shared.Attributes;

namespace Lead_Triage_NLP.ValueObjects;

public enum TermIntentCategory
{
    [DisplayText("Super Intent")]
    SuperIntent,
    [DisplayText("Intent")]
    Intent,
    [DisplayText("Neutral")]
    Neutral,
    [DisplayText("Negative")]
    Negative,
    [DisplayText("Super Negative")]
    SuperNegative
}
