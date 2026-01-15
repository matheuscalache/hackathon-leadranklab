
using Lead_Triage_NLP.ValueObjects;

namespace Lead_Triage_NLP.Entities;

public class Vocabulary
{
    public Guid Id { get; set; }

    public string Term { get; set; } = string.Empty;

    public TermIntent Intent { get; set; } = new();

    public override string ToString()
    {
        return $"{Term} - {Intent.Weight}";
    }
}
