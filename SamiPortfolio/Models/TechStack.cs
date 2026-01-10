using System.ComponentModel.DataAnnotations;

namespace SamiPortfolio.Models;

public class TechStack
{
    [Required]
    public required string Name { get; set; }

    [Required]
    public required string LogoUrl { get; set; }
}
