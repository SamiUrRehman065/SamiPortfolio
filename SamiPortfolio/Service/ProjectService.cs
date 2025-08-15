using SamiPortfolio.Models;

namespace SamiPortfolio.Service
{
    public class ProjectService
    {
        private readonly List<Project> _projects;
        public ProjectService()
        {
            _projects = new List<Project>
            {
                new Project
                {
                    Name = "ELibraryManagement System",
                    Description = "A full-stack ASP.NET Web Forms application for managing digital library operations, featuring role-based access, book inventory, member management, publisher records, session control, and a SQL Server backend with responsive Bootstrap UI.",
                    ImageUrl = "/images/libraryManagement.png",
                    GitHubUrl = "https://github.com/SamiUrRehman065/ELibraryManagement",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "ASP.NET Web Forms", LogoUrl = "/images/ASP.NET.webp" },
                        new TechStack { Name = ".NET", LogoUrl = "/images/NET.webp" },
                        new TechStack { Name = "C#", LogoUrl = "/images/CSharp.webp" },
                        new TechStack { Name = "HTML", LogoUrl = "/images/HTML.webp" },
                        new TechStack { Name = "CSS", LogoUrl = "/images/CSS.webp" },
                        new TechStack { Name = "JavaScript", LogoUrl = "/images/JAVASCRIPT.webp" },
                        new TechStack { Name = "SQL Server", LogoUrl = "/images/SQL.webp" },
                        new TechStack { Name = "Bootstrap", LogoUrl = "/images/BOOTSTRAP.webp" },
                        new TechStack { Name = "FontAwesome", LogoUrl = "/images/FontAwesome.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "InventoryHub",
                    Description = "A modular inventory management system built with Blazor WebAssembly, EF Core, and ASP.NET Core Minimal APIs featuring clean separation of concerns, DTO-driven communication, reusable Blazor components, EF Core migrations, and a SQL Server backend with Bootstrap-styled UI.",
                    ImageUrl = "/images/InventoryHub.jpeg",
                    GitHubUrl = "https://github.com/SamiUrRehman065/InventoryHub",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "Blazor WebAssembly", LogoUrl = "/images/BLAZOR.webp" },
                        new TechStack { Name = "ASP.NET Core Minimal APIs", LogoUrl = "/images/ASP.NET.webp" },
                        new TechStack { Name = ".NET 8", LogoUrl = "/images/NET.webp" },
                        new TechStack { Name = "C#", LogoUrl = "/images/CSharp.webp" },
                        new TechStack { Name = "HTML", LogoUrl = "/images/HTML.webp" },
                        new TechStack { Name = "CSS", LogoUrl = "/images/CSS.webp" },
                        new TechStack { Name = "JavaScript", LogoUrl = "/images/JAVASCRIPT.webp" },
                        new TechStack { Name = "SQL Server", LogoUrl = "/images/SQL.webp" },
                        new TechStack { Name = "Entity Framework Core", LogoUrl = "/images/EF CORE.webp" },
                        new TechStack { Name = "Bootstrap", LogoUrl = "/images/BOOTSTRAP.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "AllInOne Management System",
                    Description = "A modular, offline-first Windows Forms application built in C# with SQL Server backend, designed for small-to-medium businesses to manage orders, customers, ledgers, raw materials, production, cash flow, and summary reports  all in one place. Features robust deployment, secure login, and real-world usability across all modules.",
                    ImageUrl = "/images/AllInOneManagement.png",
                    GitHubUrl = "https://github.com/SamiUrRehman065/AllInOneManagement",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "Windows Forms", LogoUrl = "/images/WinForms.webp" },
                        new TechStack { Name = "C#", LogoUrl = "/images/CSharp.webp" },
                        new TechStack { Name = ".NET", LogoUrl = "/images/NET.webp" },
                        new TechStack { Name = "Guna UI", LogoUrl = "/images/GunaUI.webp" },
                        new TechStack { Name = "SQL Server", LogoUrl = "/images/SQL.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "SafeVault — Secure User Management System",
                    Description = "A secure, modular ASP.NET Core web application for managing users, roles, and profiles with role-based access control, session-aware authentication, and admin-level activation/deactivation. Built with Identity Framework, EF Core, and Bootstrap, it provides robust security measures, real-time validation, and responsive UI for professional-grade user administration.",
                    ImageUrl = "/images/SafeVault.jpeg",
                    GitHubUrl = "https://github.com/SamiUrRehman065/SafeVault",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "ASP.NET Core 8.0", LogoUrl = "/images/ASP.NET.webp" },
                        new TechStack { Name = "Entity Framework Core", LogoUrl = "/images/EF CORE.webp" },
                        new TechStack { Name = "C#", LogoUrl = "/images/CSharp.webp" },
                        new TechStack { Name = "HTML", LogoUrl = "/images/HTML.webp" },
                        new TechStack { Name = "CSS", LogoUrl = "/images/CSS.webp" },
                        new TechStack { Name = "SQL Server", LogoUrl = "/images/SQL.webp" },
                        new TechStack { Name = "Bootstrap 5", LogoUrl = "/images/BOOTSTRAP.webp" },
                        new TechStack { Name = "Razor Pages", LogoUrl = "/images/RAZOR.webp" },
                        new TechStack { Name = "Identity Framework", LogoUrl = "/images/Identity.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "UserManagementAPI",
                    Description = "A clean, scalable ASP.NET Core Web API featuring full CRUD functionality, Swagger UI for interactive testing, in-memory data simulation, and dependency injection for maintainable, modular architecture.",
                    ImageUrl = "/images/UserManagementAPI.jpeg",
                    GitHubUrl = "https://github.com/SamiUrRehman065/UserManagementAPI",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "ASP.NET Core 8", LogoUrl = "/images/ASP.NET.webp" },
                        new TechStack { Name = "C#", LogoUrl = "/images/CSharp.webp" },
                        new TechStack { Name = "HTML", LogoUrl = "/images/HTML.webp" },
                        new TechStack { Name = "CSS", LogoUrl = "/images/CSS.webp" },
                        new TechStack { Name = "JavaScript", LogoUrl = "/images/JAVASCRIPT.webp" },
                        new TechStack { Name = "Swagger / OpenAPI", LogoUrl = "/images/Swagger.webp" },
                        new TechStack { Name = "In-Memory Data", LogoUrl = "/images/Database.webp" },
                        new TechStack { Name = "Bootstrap", LogoUrl = "/images/BOOTSTRAP.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "EventEase — Blazor Event Management App",
                    Description = "A sleek, scalable Blazor (.NET 8) web application for event organizers and attendees, offering smooth browsing, registration, smart validation, and fully responsive design with production-ready polish.",
                    ImageUrl = "/images/EventEase.jpeg",
                    GitHubUrl = "https://github.com/SamiUrRehman065/EventEase",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "ASP.NET Core 8", LogoUrl = "/images/ASP.NET.webp" },
                        new TechStack { Name = "Blazor", LogoUrl = "/images/BLAZOR.webp" },
                        new TechStack { Name = "C#", LogoUrl = "/images/CSharp.webp" },
                        new TechStack { Name = "Bootstrap 5", LogoUrl = "/images/BOOTSTRAP.webp" },
                        new TechStack { Name = "HTML", LogoUrl = "/images/HTML.webp" },
                        new TechStack { Name = "CSS", LogoUrl = "/images/CSS.webp" },
                        new TechStack { Name = "JavaScript Interop", LogoUrl = "/images/JAVASCRIPT.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "Phone Book Management System",
                    Description = "A modular, data-structure-driven desktop application in C# using Windows Forms and SQL Server. Implements Trie, Hash Table, and Linked List for efficient contact management, with modular UI, category-based filtering, and SQL-backed persistence.",
                    ImageUrl = "/images/PhoneBookManagement.png",
                    GitHubUrl = "https://github.com/SamiUrRehman065/PhoneBookManagementSystem",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "Windows Forms", LogoUrl = "/images/WinForms.webp" },
                        new TechStack { Name = "C#", LogoUrl = "/images/CSharp.webp" },
                        new TechStack { Name = ".NET Framework", LogoUrl = "/images/NET.webp" },
                        new TechStack { Name = "SQL Server", LogoUrl = "/images/SQL.webp" },
                        new TechStack { Name = "Trie / Hash Table / Linked List", LogoUrl = "/images/DataStructures.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "Islam World First Semester Web Project",
                    Description = "A multi-page educational website introducing the foundational pillars and teachings of Islam. Built with semantic HTML, modular CSS, basic JavaScript, and Bootstrap 4.3.1. Deployed live on Vercel for public access.",
                    ImageUrl = "/images/IslamWorld.jpeg",
                    GitHubUrl = "https://github.com/SamiUrRehman065/Islamic-Study",
                    DemoUrl = "https://islamic-study.vercel.app",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "HTML5", LogoUrl = "/images/HTML.webp" },
                        new TechStack { Name = "CSS3", LogoUrl = "/images/CSS.webp" },
                        new TechStack { Name = "JavaScript", LogoUrl = "/images/JAVASCRIPT.webp" },
                        new TechStack { Name = "Bootstrap 4", LogoUrl = "/images/BOOTSTRAP.webp" },
                        new TechStack { Name = "Vercel", LogoUrl = "/images/Vercel.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "Supermart Management System",
                    Description = "A modular, desktop-based retail management system built with C++/CLI and .NET Framework. Supports customer registration, product browsing, cart management, billing with discounts, and admin operations using file-based persistence and Windows Forms GUI.",
                    ImageUrl = "/images/SupermartManagement.png",
                    GitHubUrl = "https://github.com/SamiUrRehman065/SupermartManagementSystem",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "C++/CLI", LogoUrl = "/images/C++.webp" },
                        new TechStack { Name = ".NET Framework", LogoUrl = "/images/NET.webp" },
                        new TechStack { Name = "Windows Forms", LogoUrl = "/images/WinForms.webp" },
                        new TechStack { Name = "Text Files (.txt)", LogoUrl = "/images/File.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                },

                new Project
                {
                    Name = "Computer Programming Journey — Beginner C++ Projects",
                    Description = "A curated collection of beginner-level C++ programs from my first semester. Includes math, logic, conversion tools, simulations, file I/O, and basic data structures. Demonstrates step-by-step learning from syntax to building small real-world systems.",
                    ImageUrl = "/images/ComputerProgrammingJourney.png",
                    GitHubUrl = "https://github.com/SamiUrRehman065/ComputerProgrammingJourney",
                    TechStacks = new List<TechStack>
                    {
                        new TechStack { Name = "C++", LogoUrl = "/images/CPP.webp" },
                        new TechStack { Name = "Console Applications", LogoUrl = "/images/Console.webp" },
                        new TechStack { Name = "File I/O", LogoUrl = "/images/File.webp" },
                        new TechStack { Name = "Data Structures", LogoUrl = "/images/DataStructures.webp" },
                        new TechStack { Name = "Git + GitHub", LogoUrl = "/images/VersionControl.webp" }
                    }
                }
            };
        }
            
        public List<Project> GetProjects()
        {
            return _projects;

            // Add more projects here
        }
        
    }
}
