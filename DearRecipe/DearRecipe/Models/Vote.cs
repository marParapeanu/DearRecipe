namespace DearRecipe.Models
{
    public class Vote
    {
        public string UserId { get; set; } = string.Empty;
        public int RecipeId { get; set; }

        public ApplicationUser? User { get; set; }
        public Recipe? Recipe { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
