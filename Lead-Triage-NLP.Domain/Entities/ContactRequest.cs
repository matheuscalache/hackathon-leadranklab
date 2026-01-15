namespace Lead_Triage_NLP.Domain.Entities;

public class ContactRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Message { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public override string ToString()
    {
        return $"{Email} - {Message}";
    }
}