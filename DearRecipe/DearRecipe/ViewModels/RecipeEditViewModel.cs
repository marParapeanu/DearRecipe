using DearRecipe.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DearRecipe.ViewModels
{
    public class RecipeEditViewModel : RecipeCreateViewModel
    {
        public int Id { get; set; }

        [BindNever]
        [ValidateNever]
        public List<RecipeMedia> ExistingPhotos { get; set; } = new();

        public List<int>? RemovePhotoIds { get; set; }
    }
}
