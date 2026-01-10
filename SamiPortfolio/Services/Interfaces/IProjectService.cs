using SamiPortfolio.Models;

namespace SamiPortfolio.Services.Interfaces;

public interface IProjectService
{
    Task<List<Project>> GetProjectsAsync();
    Task<Project?> GetProjectByNameAsync(string name);
}