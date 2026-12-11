using DearRecipe.Data;
using DearRecipe.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DearRecipe.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db;

        public HomeController(ApplicationDbContext context)
        {
            db = context;
        }

        public async Task<IActionResult> Index()
        {
            var sort = HttpContext.Request.Query["sort"].ToString();


            IQueryable<Recipe> recipes = db.Recipes
                .Include(r => r.User)
                .Include(r => r.Media)
                .Include(v => v.Votes);

            if (sort=="popular")
            {
                recipes=recipes
                    .OrderByDescending(r => r.Votes.Count)
                    .ThenByDescending(r => r.CreatedAt)
                    .ThenByDescending(r => r.Id);
            }
            else
            {
                recipes = recipes
                    .OrderByDescending(r => r.CreatedAt)
                    .ThenByDescending(r => r.Id);
            }


            if (TempData.ContainsKey("message"))
            {
                ViewBag.Message = TempData["message"];
                ViewBag.MessageType = TempData["messageType"];
            }
            
            int _perPage = 6;
            int totalItems = await recipes.CountAsync();
            int lastPage = (int)Math.Ceiling((double)totalItems / _perPage);

            if (!int.TryParse(HttpContext.Request.Query["page"], out int currentPage) || currentPage < 1)
            {
                currentPage = 1;
            }

            if (lastPage > 0 && currentPage > lastPage)
            {
                currentPage = lastPage;
            }

            var offset = (currentPage - 1) * _perPage;

            var paginatedRecipes = await recipes.Skip(offset)
                                                .Take(_perPage)
                                                .ToListAsync();
            ViewBag.lastPage = lastPage;
            ViewBag.CurrentPage = currentPage;

            ViewBag.Recipes = paginatedRecipes;

            ViewBag.Sort = sort;

            ViewBag.PaginationBaseUrl = sort== "popular" 
                                        ? "/Home/Index/?sort=popular&page=" 
                                        : "/Home/Index/?page=";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
