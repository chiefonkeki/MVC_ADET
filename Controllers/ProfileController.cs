using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            var prof = new ProfileViewModel
            {
                FullName = "JD",
                Course = "BS Computer Science",
                Bio = "Okay lang.",
                FullName = "Reign Allyson T. Lasco",
                Course = "Bachelor of Science in Computer Science",
                Bio = "I am a passionate software developer with a strong interest in web development and data science. I enjoy creating innovative solutions to complex problems and continuously learning new technologies.",
                Portfolio = new List<PortfolioItem>
                {
                    new()
                    {
                        Title = "CS Calculator",
                        Description = "I made a calculator using C# and .NET Core. It can perform basic arithmetic operations and has a user-friendly interface.",
                        Tags = new() { "C#", ".NET Core" }
                    },
                    new()
                    {
                        Title = "Web Portfolio",
                        Description = "A responsive web portfolio showcasing my projects and skills.",
                        Tags = new() { "JavaScript", "CSS" }
                    }
                }
            };

            return View(prof);
        }
    }
}
