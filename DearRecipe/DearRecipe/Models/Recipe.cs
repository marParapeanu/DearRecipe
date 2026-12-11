using System.ComponentModel.DataAnnotations;

namespace DearRecipe.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title can have at most {1} characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "The story is required.")]
        public string Story { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingredients are required.")]
        public string Ingredients { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preparation method is required.")]
        public string PreparationMethod { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Preparation time must be a positive whole number.")]
        public int PreparationTime { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Servings must be a positive whole number.")]
        public int Servings { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public ICollection<RecipeMedia> Media { get; set; } = new List<RecipeMedia>();

        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
