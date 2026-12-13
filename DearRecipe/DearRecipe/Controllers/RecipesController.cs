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

            ViewBag.CanEdit = recipe.UserId == userId;
            ViewBag.CanDelete = recipe.UserId == userId || User.IsInRole("Admin");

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
            var ingredients = await ValidateRecipeFormAsync(model);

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

            var savedFiles = new List<string>();

            try
            {
                await AddPhotosAsync(model.Photos, recipe, savedFiles);
                _db.Recipes.Add(recipe);
                await _db.SaveChangesAsync();
            }
            catch
            {
                DeleteFiles(savedFiles);
                throw;
            }

            TempData["SuccessMessage"] = "Your recipe was published.";
            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        [Authorize]
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Edit(int id)
        {
            var recipe = await _db.Recipes
                .Include(r => r.Media)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            if (!IsAuthor(recipe))
            {
                return RedirectWithAccessDenied(id);
            }

            var model = new RecipeEditViewModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Story = recipe.Story,
                Ingredients = recipe.Ingredients
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList(),
                PreparationMethod = recipe.PreparationMethod,
                PreparationTime = recipe.PreparationTime,
                Servings = recipe.Servings,
                CategoryId = recipe.CategoryId,
                ExistingPhotos = GetImages(recipe),
                Categories = await GetCategoryOptionsAsync()
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(60 * 1024 * 1024)]
        public async Task<IActionResult> Edit(int id, RecipeEditViewModel model)
        {
            var recipe = await _db.Recipes
                .Include(r => r.Media)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            if (!IsAuthor(recipe))
            {
                return RedirectWithAccessDenied(id);
            }

            var ingredients = await ValidateRecipeFormAsync(model);

            if (!ModelState.IsValid)
            {
                model.Id = recipe.Id;
                model.ExistingPhotos = GetImages(recipe);
                model.Categories = await GetCategoryOptionsAsync();
                return View(model);
            }

            recipe.Title = model.Title.Trim();
            recipe.Story = model.Story.Trim();
            recipe.Ingredients = string.Join("\n", ingredients);
            recipe.PreparationMethod = model.PreparationMethod.Trim();
            recipe.PreparationTime = model.PreparationTime!.Value;
            recipe.Servings = model.Servings!.Value;
            recipe.CategoryId = model.CategoryId!.Value;

            var removeIds = model.RemovePhotoIds ?? new List<int>();
            var removedMedia = recipe.Media.Where(m => removeIds.Contains(m.Id)).ToList();
            _db.RecipeMedia.RemoveRange(removedMedia);

            var savedFiles = new List<string>();

            try
            {
                await AddPhotosAsync(model.Photos, recipe, savedFiles);
                await _db.SaveChangesAsync();
            }
            catch
            {
                DeleteFiles(savedFiles);
                throw;
            }

            DeleteFiles(GetUploadedFilePaths(removedMedia));

            TempData["SuccessMessage"] = "Your recipe was updated.";
            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var recipe = await _db.Recipes
                .Include(r => r.Media)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            if (!IsAuthor(recipe) && !User.IsInRole("Admin"))
            {
                return RedirectWithAccessDenied(id);
            }

            var files = GetUploadedFilePaths(recipe.Media);

            _db.Recipes.Remove(recipe);
            await _db.SaveChangesAsync();

            DeleteFiles(files);

            TempData["message"] = "The recipe was deleted.";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Index", "Home");
        }

        private bool IsAuthor(Recipe recipe)
        {
            return recipe.UserId == _userManager.GetUserId(User);
        }

        private IActionResult RedirectWithAccessDenied(int id)
        {
            TempData["message"] = "You can only edit or delete your own recipes.";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task<List<string>> ValidateRecipeFormAsync(RecipeCreateViewModel model)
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

            foreach (var photo in model.Photos ?? new List<IFormFile>())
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

            return ingredients;
        }

        private async Task AddPhotosAsync(List<IFormFile>? photos, Recipe recipe, List<string> savedFiles)
        {
            if (photos == null || photos.Count == 0)
            {
                return;
            }

            var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "recipes");
            Directory.CreateDirectory(uploadFolder);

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
        }

        private List<string> GetUploadedFilePaths(IEnumerable<RecipeMedia> media)
        {
            return media
                .Where(m => m.Source == MediaSource.Upload)
                .Select(m => Path.Combine(_env.WebRootPath, m.Path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)))
                .ToList();
        }

        private static void DeleteFiles(IEnumerable<string> files)
        {
            foreach (var file in files)
            {
                if (System.IO.File.Exists(file))
                {
                    System.IO.File.Delete(file);
                }
            }
        }

        private static List<RecipeMedia> GetImages(Recipe recipe)
        {
            return recipe.Media.Where(m => m.Type == MediaType.Image).ToList();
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
