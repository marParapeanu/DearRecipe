using DearRecipe.Data;
using DearRecipe.Models;
using DearRecipe.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DearRecipe.Controllers
{
    public class RecipesController : Controller
    {
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageSizeBytes = 5 * 1024 * 1024;
        private const int MaxIngredientLength = 100;

        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public RecipesController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            _db = db;
            _userManager = userManager;
            _env = env;
        }

        public async Task<IActionResult> Details(int id)
        {
            var recipe = await _db.Recipes
                .Include(r => r.Category)
                .Include(r => r.User)
                .Include(r => r.Media)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }


            ViewBag.VoteCount = await _db.Votes.CountAsync(v => v.RecipeId == id);

            var userId = _userManager.GetUserId(User);
            ViewBag.HasVoted = userId != null
                                             && await _db.Votes.AnyAsync(
                                                    v => v.RecipeId == id 
                                                    && v.UserId == userId);

            return View(recipe);
        }

        [Authorize]
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Create()
        {
            var model = new RecipeCreateViewModel
            {
                Categories = await GetCategoryOptionsAsync()
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(60 * 1024 * 1024)]
        public async Task<IActionResult> Create(RecipeCreateViewModel model)
        {
            if (model.CategoryId.HasValue &&
                !await _db.Categories.AnyAsync(c => c.Id == model.CategoryId.Value))
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Please choose a valid category.");
            }

            var ingredients = (model.Ingredients ?? new List<string>())
                .Select(i => i.Trim())
                .Where(i => i.Length > 0)
                .ToList();

            if (ingredients.Count == 0)
            {
                ModelState.AddModelError(nameof(model.Ingredients), "Add at least one ingredient.");
            }
            else if (ingredients.Any(i => i.Length > MaxIngredientLength))
            {
                ModelState.AddModelError(nameof(model.Ingredients),
                    $"An ingredient can have at most {MaxIngredientLength} characters.");
            }

            model.Ingredients = ingredients;

            var photos = model.Photos ?? new List<IFormFile>();

            foreach (var photo in photos)
            {
                var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

                if (!AllowedImageExtensions.Contains(extension))
                {
                    ModelState.AddModelError(nameof(model.Photos),
                        $"\"{photo.FileName}\" is not a supported image. Please use .jpg, .jpeg, .png or .webp.");
                }
                else if (photo.Length == 0)
                {
                    ModelState.AddModelError(nameof(model.Photos), $"\"{photo.FileName}\" is empty.");
                }
                else if (photo.Length > MaxImageSizeBytes)
                {
                    ModelState.AddModelError(nameof(model.Photos), $"\"{photo.FileName}\" is larger than 5 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoryOptionsAsync();
                return View(model);
            }

            var recipe = new Recipe
            {
                Title = model.Title.Trim(),
                Story = model.Story.Trim(),
                Ingredients = string.Join("\n", ingredients),
                PreparationMethod = model.PreparationMethod.Trim(),
                PreparationTime = model.PreparationTime!.Value,
                Servings = model.Servings!.Value,
                CategoryId = model.CategoryId!.Value,
                UserId = _userManager.GetUserId(User)!,
                CreatedAt = DateTime.UtcNow
            };

            var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "recipes");
            Directory.CreateDirectory(uploadFolder);
            var savedFiles = new List<string>();

            try
            {
                foreach (var photo in photos)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName).ToLowerInvariant()}";
                    var fullPath = Path.Combine(uploadFolder, fileName);

                    await using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }

                    savedFiles.Add(fullPath);

                    recipe.Media.Add(new RecipeMedia
                    {
                        Type = MediaType.Image,
                        Source = MediaSource.Upload,
                        Path = $"/uploads/recipes/{fileName}"
                    });
                }

                _db.Recipes.Add(recipe);
                await _db.SaveChangesAsync();
            }
            catch
            {
                foreach (var file in savedFiles)
                {
                    if (System.IO.File.Exists(file))
                    {
                        System.IO.File.Delete(file);
                    }
                }

                throw;
            }

            TempData["SuccessMessage"] = "Your recipe was published.";
            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        private async Task<IEnumerable<SelectListItem>> GetCategoryOptionsAsync()
        {
            return await _db.Categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();
        }
    }
}
