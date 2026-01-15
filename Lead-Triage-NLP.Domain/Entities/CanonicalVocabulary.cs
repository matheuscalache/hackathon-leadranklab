
using Lead_Triage_NLP.ValueObjects;

namespace Lead_Triage_NLP.Entities;

public class CanonicalVocabulary
{
    public Guid Id { get; set; }

    public string CanonicalTerm { get; set; } = string.Empty;

    public List<string> SurfaceFormsEn { get; set; } = new();

    public List<string> SurfaceFormsNl { get; set; } = new();

    public string Sentiment { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{CanonicalTerm} - {Sentiment} ({Category})";
    }
}
