namespace Lead_Triage_NLP.Shared.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public class DisplayTextAttribute : Attribute
{
    public string Text { get; }
    public DisplayTextAttribute(string text) => Text = text;
}
