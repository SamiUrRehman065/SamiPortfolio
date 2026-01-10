using System.ComponentModel.DataAnnotations;

namespace SamiPortfolio.Models;

public class ContactMessage
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    public required string Name { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Subject is required")]
    [StringLength(200)]
    public required string Subject { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [StringLength(2000)]
    public required string Message { get; set; }

    public string? Website { get; set; } // Honeypot field
}
