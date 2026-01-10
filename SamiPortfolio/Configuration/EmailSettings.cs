namespace SamiPortfolio.Configuration;

public class EmailSettings
{
    public const string SectionName = "EmailSettings";

    public required string SmtpHost { get; set; }
    public int SmtpPort { get; set; } = 587;
    public required string FromEmail { get; set; }
    public required string ToEmail { get; set; }
    public required string AppPassword { get; set; }
    public bool EnableSsl { get; set; } = true;
}