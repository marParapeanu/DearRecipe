using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using DearRecipe.Models;
using DearRecipe.Data;


namespace DearRecipe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext db;

        public CategoriesController(ApplicationDbContext context)
        {
            db = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (TempData.ContainsKey("message"))
            {
                ViewBag.Message = TempData["message"];
                ViewBag.MessageType = TempData["messageType"];
            }

            var categories = await (from category in db.Categories
                                    orderby category.Name
                                    select category).ToListAsync();

            ViewBag.Categories = categories;
           
            return View();
        }

        //nu are niciun sens sa avem Show: nu avem alte informatii despre o categorie,
        //doar numele si lista de retete, care se poate vedea in Index

        [HttpGet]
        public IActionResult New()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> New(Category cat)
        {

            bool nameExists = await db.Categories.AnyAsync(c => c.Name == cat.Name);
            if (nameExists)
            {
                ModelState.AddModelError("Name", "A category with this name already exists");
            }

            if (ModelState.IsValid)
            {
                db.Categories.Add(cat);
                await db.SaveChangesAsync();
                TempData["message"] = "Category added successfully";
                TempData["messageType"] = "alert-success";
                return RedirectToAction("Index");
            }
            else
            {
                return View(cat);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Category? category = await db.Categories.FindAsync(id);

            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Category requestCategory)
        {
            Category? category = await db.Categories.FindAsync(id);

            if (category is null)
            {
                return NotFound();
            }

            bool nameExists = await db.Categories.AnyAsync(c => c.Name == requestCategory.Name && c.Id != id);
            if (nameExists)
            {
                ModelState.AddModelError("Name", "A category with this name already exists");
            }

            if (ModelState.IsValid)
            {
                category.Name = requestCategory.Name;
                await db.SaveChangesAsync();
                TempData["message"] = "Category updated successfully";
                TempData["messageType"] = "alert-success";
                return RedirectToAction("Index");
            }
            else
            {
                return View(requestCategory);
            }


        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Category? category = await db.Categories.FindAsync(id);

            if (category is null)
            {
                return NotFound();
            }

            int recipeCount = await (from recipe in db.Recipes
                                     where recipe.CategoryId == id
                                     select recipe).CountAsync();

            if (recipeCount > 0)
            {   
                if(recipeCount == 1)
                {
                    TempData["message"] = $"This category has {recipeCount} recipe, so it cannot be deleted. Move it to another category first.";
                }
                else
                {
                    TempData["message"] = $"This category has {recipeCount} recipes, so it cannot be deleted. Move them to another category first.";
                }
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Index");
            }


            db.Categories.Remove(category);
            await db.SaveChangesAsync();
            TempData["message"] = "Category deleted successfully";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Index");
        }
    }
}
