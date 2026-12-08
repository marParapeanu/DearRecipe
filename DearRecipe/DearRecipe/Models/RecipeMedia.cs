using System.ComponentModel.DataAnnotations;

namespace DearRecipe.Models
{
    public enum MediaType
    {
        Image = 0,
        Video = 1
    }

    public enum MediaSource
    {
        Upload = 0,
        Embed = 1
    }

    public class RecipeMedia
    {
        public int Id { get; set; }

        public int RecipeId { get; set; }
        public Recipe? Recipe { get; set; }

        public MediaType Type { get; set; }

        public MediaSource Source { get; set; }

        [Required]
        [StringLength(500)]
        public string Path { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Caption { get; set; }
    }
}
