using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SamiPortfolio.Models;
using SamiPortfolio.Service;
using System.Collections.Generic;

namespace SamiPortfolio.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly ProjectService _projectService;

        public List<Project> Projects { get; set; }

        public IndexModel(ILogger<IndexModel> logger, ProjectService projectService)
        {
            _logger = logger;
            _projectService = projectService;
        }

        public void OnGet()
        {
            Projects = _projectService.GetProjects();
        }
    }
}
