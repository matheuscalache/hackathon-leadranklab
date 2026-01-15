using System.Reflection;
using Lead_Triage_NLP.Shared.Attributes;

namespace Lead_Triage_NLP.ValueObjects;

public class TermIntent
{
    public double Weight { get; set; }

    public TermIntentCategory Category
    {
        get => CalculateCategory(Weight);
    }

    public string CategoryDisplay
    {
        get => GetCategoryDisplay(Category);
    }

    private static TermIntentCategory CalculateCategory(double weight)
    {
        if (weight >= 0.6 && weight <= 1.0)
            return TermIntentCategory.SuperIntent;
        else if (weight >= 0.1 && weight < 0.6)
            return TermIntentCategory.Intent;
        else if (weight == 0.0)
            return TermIntentCategory.Neutral;
        else if (weight > -0.5 && weight < 0.0)
            return TermIntentCategory.Negative;
        else if (weight >= -1.0 && weight <= -0.4)
            return TermIntentCategory.SuperNegative;

        return TermIntentCategory.Neutral; // Default fallback
    }

    private static string GetCategoryDisplay(TermIntentCategory category)
    {
        var field = category.GetType().GetField(category.ToString());
        var attribute = field?.GetCustomAttribute<DisplayTextAttribute>();
        return attribute?.Text ?? category.ToString();
    }

    public override string ToString()
    {
        return $"{CategoryDisplay} (Weight: {Weight})";
    }
}
