using System.Text.Json;
using SamiPortfolio.Models;
using SamiPortfolio.Services.Interfaces;

namespace SamiPortfolio.Services;

public class ProjectService : IProjectService
{
    private readonly string _dataPath;
    private readonly ILogger<ProjectService> _logger;
    private List<Project>? _cachedProjects;

    public ProjectService(IWebHostEnvironment env, ILogger<ProjectService> logger)
    {
        _dataPath = Path.Combine(env.ContentRootPath, "Data", "projects.json");
        _logger = logger;
    }

    public async Task<List<Project>> GetProjectsAsync()
    {
        if (_cachedProjects is not null)
            return _cachedProjects;

        if (!File.Exists(_dataPath))
        {
            _logger.LogWarning("Projects data file not found at {Path}", _dataPath);
            return [];
        }

        try
        {
            var json = await File.ReadAllTextAsync(_dataPath);
            _cachedProjects = JsonSerializer.Deserialize<List<Project>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? [];

            _logger.LogInformation("Loaded {Count} projects from data file", _cachedProjects.Count);
            return _cachedProjects;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load projects data");
            return [];
        }
    }

    public async Task<Project?> GetProjectByNameAsync(string name)
    {
        var projects = await GetProjectsAsync();
        return projects.FirstOrDefault(p =>
            p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}