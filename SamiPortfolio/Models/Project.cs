using System.ComponentModel.DataAnnotations;

namespace SamiPortfolio.Models;

public class Project
{
    [Required]
    public required string Name { get; set; }

    [Required]
    public required string Description { get; set; }

    [Required]
    public required string ImageUrl { get; set; }

    [Url]
    public required string GitHubUrl { get; set; }

    [Url]
    public string? DemoUrl { get; set; }

    public List<TechStack> TechStacks { get; set; } = [];
}
