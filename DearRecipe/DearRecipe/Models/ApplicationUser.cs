using Microsoft.AspNetCore.Identity;

namespace DearRecipe.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // DateTime.UtcNow is used to add the exact time of the account creation,
        // added when the account is created (obv)


    }
}
