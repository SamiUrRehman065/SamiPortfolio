using Microsoft.AspNetCore.Mvc;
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
        private readonly IContactService _contactService;

        public List<Project> Projects { get; set; }
        [BindProperty] public ContactMessage Contact { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public IndexModel(ILogger<IndexModel> logger, ProjectService projectService, IContactService contactService)
        {
            _logger = logger;
            _projectService = projectService;
            _contactService = contactService;
        }

        public void OnGet()
        {
            Projects = _projectService.GetProjects();
        }
        public JsonResult OnPostContact()
        {
            var message = new ContactMessage
            {
                Name = Request.Form["Name"],
                Email = Request.Form["Email"],
                Subject = Request.Form["Subject"],
                Message = Request.Form["Message"]
            };

            if (string.IsNullOrWhiteSpace(message.Name) ||
                string.IsNullOrWhiteSpace(message.Email) ||
                string.IsNullOrWhiteSpace(message.Subject) ||
                string.IsNullOrWhiteSpace(message.Message))
            {
                return new JsonResult(new { success = false, message = "All fields are required!" });
            }

            string error;
            bool success = _contactService.SendMessage(message, out error);

            return new JsonResult(new { success, message = success ? "Message sent successfully!" : error });
        }


    }
}
