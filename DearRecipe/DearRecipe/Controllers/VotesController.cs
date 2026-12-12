using Microsoft.AspNetCore.Mvc;
using DearRecipe.Data;
using DearRecipe.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace DearRecipe.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class VotesController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;

        public VotesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> New(int recipeId)
        {
            bool recipeExists = await db.Recipes.AnyAsync(r => r.Id == recipeId);
            if (!recipeExists)
            {
                TempData["message"] = "Recipe not found";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Index", "Home");
            }

            string userId = _userManager.GetUserId(User)!;

            bool hasVoted = await db.Votes.AnyAsync(
                                            v => v.RecipeId == recipeId 
                                            && v.UserId == userId);

            if (!hasVoted)
            {
                var vote = new Vote
                {
                    RecipeId = recipeId,
                    UserId = userId
                };
                db.Votes.Add(vote);
            }

            await db.SaveChangesAsync();

            int count = await db.Votes.CountAsync(v => v.RecipeId == recipeId);

            if (Request.Headers["X-Requested-With"] == "fetch")
            {
                return Json(new { count });
            }

            return RedirectToAction("Details", "Recipes", new { id = recipeId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int recipeId)
        {
            string userId = _userManager.GetUserId(User)!;
            var vote = await db.Votes.FindAsync(userId, recipeId);

            if (vote != null)
            {
                db.Votes.Remove(vote);
                await db.SaveChangesAsync();
            }

            int count = await db.Votes.CountAsync(v => v.RecipeId == recipeId);

            if (Request.Headers["X-Requested-With"] == "fetch")
            {
                return Json(new { count });
            }

            return RedirectToAction("Details", "Recipes", new { id = recipeId });
        }

    }
}
