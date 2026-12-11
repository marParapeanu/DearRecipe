using Microsoft.AspNetCore.Mvc;

namespace DearRecipe.Controllers
{
    public class VotesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
