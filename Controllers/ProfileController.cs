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
                Portfolio = new List<PortfolioItem>
                {
                    new()
                    {
                        Title = "Idk What is This",
                        Description = "Ayos lang",
                        Url = "https://github.com/yourname/project",
                        Tags = new() { "C#", "ASP.NET Core" }
                    },
                    new()
                    {
                        Title = "Woahhhhh",
                        Description = "Wowww",
                        Tags = new() { "JavaScript", "CSS" }
                    }
                }
            };

            return View(prof);
        }
    }
}
