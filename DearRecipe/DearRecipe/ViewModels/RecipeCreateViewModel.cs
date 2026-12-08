using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DearRecipe.ViewModels
{
    public class RecipeCreateViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title can have at most {1} characters.")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please tell the story behind your recipe.")]
        [Display(Name = "The story (a memory, a poem, a letter...)")]
        public string Story { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingredients are required.")]
        [Display(Name = "Ingredients")]
        public string Ingredients { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preparation method is required.")]
        [Display(Name = "Preparation method")]
        public string PreparationMethod { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preparation time is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Preparation time must be a positive whole number.")]
        [Display(Name = "Preparation time (minutes)")]
        public int? PreparationTime { get; set; }

        [Required(ErrorMessage = "Number of servings is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Servings must be a positive whole number.")]
        [Display(Name = "Servings")]
        public int? Servings { get; set; }

        [Required(ErrorMessage = "Please choose a category.")]
        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [Display(Name = "Photos")]
        public List<IFormFile> Photos { get; set; } = new();

        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
