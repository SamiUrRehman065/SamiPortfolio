namespace SamiPortfolio.Models
{
    public class Project
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string GitHubUrl { get; set; }
        public string DemoUrl { get; set; }
        public List<TechStack> TechStacks { get; set; }
    }
}
