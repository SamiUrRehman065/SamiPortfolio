using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SamiPortfolio.Models;
using SamiPortfolio.Services.Interfaces;

namespace SamiPortfolio.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IProjectService _projectService;
    private readonly IContactService _contactService;

    public List<Project> Projects { get; set; } = [];

    [BindProperty]
    public ContactMessage Contact { get; set; } = default!;

    public IndexModel(
        ILogger<IndexModel> logger,
        IProjectService projectService,
        IContactService contactService)
    {
        _logger = logger;
        _projectService = projectService;
        _contactService = contactService;
    }

    public async Task OnGetAsync()
    {
        Projects = await _projectService.GetProjectsAsync();
    }

    public async Task<JsonResult> OnPostContactAsync()
    {
        var message = new ContactMessage
        {
            Name = Request.Form["Name"].ToString(),
            Email = Request.Form["Email"].ToString(),
            Subject = Request.Form["Subject"].ToString(),
            Message = Request.Form["Message"].ToString(),
            Website = Request.Form["Website"].ToString()
        };

        if (string.IsNullOrWhiteSpace(message.Name) ||
            string.IsNullOrWhiteSpace(message.Email) ||
            string.IsNullOrWhiteSpace(message.Subject) ||
            string.IsNullOrWhiteSpace(message.Message))
        {
            return new JsonResult(new { success = false, message = "All fields are required!" });
        }

        var (success, responseMessage) = await _contactService.SendMessageAsync(message);

        return new JsonResult(new { success, message = responseMessage });
    }
}
