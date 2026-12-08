
using DearRecipe.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DearRecipe.Models { 

    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Roles.Any())
                {
                    return;  
                }

                context.Roles.AddRange(
                    new IdentityRole { Id = "f7d47bf9-4f97-438d-a0a7-0ac83dd1ae30", Name = "Admin", NormalizedName = "ADMIN" },
                    new IdentityRole { Id = "f7d47bf9-4f97-438d-a0a7-0ac83dd1ae31", Name = "User", NormalizedName = "USER" }
                );

                var hasher = new PasswordHasher<ApplicationUser>();

                context.Users.AddRange(
                    new ApplicationUser
                    {
                        Id = "fe29f0b9-7be0-49dc-bdb4-56c040237a60",
                        UserName = "admin@test.com",
                        NormalizedUserName = "ADMIN@TEST.COM",
                        Email = "admin@test.com",
                        NormalizedEmail = "ADMIN@TEST.COM",
                        EmailConfirmed = true,
                        FirstName = "Admin",
                        LastName = "DearRecipe",
                        PasswordHash = hasher.HashPassword(null!, "Admin1!")
                    },
                     new ApplicationUser
                     {
                         Id = "fe29f0b9-7be0-49dc-bdb4-56c040237a61",
                         UserName = "user@test.com",
                         NormalizedUserName = "USER@TEST.COM",
                         Email = "user@test.com",
                         NormalizedEmail = "USER@TEST.COM",
                         EmailConfirmed = true,
                         FirstName = "User",
                         LastName = "Test",
                         PasswordHash = hasher.HashPassword(null!, "User1!")
                     }
                );

                context.UserRoles.AddRange(
                    new IdentityUserRole<string> { RoleId = "f7d47bf9-4f97-438d-a0a7-0ac83dd1ae30", UserId = "fe29f0b9-7be0-49dc-bdb4-56c040237a60" },
                    new IdentityUserRole<string> { RoleId = "f7d47bf9-4f97-438d-a0a7-0ac83dd1ae31", UserId = "fe29f0b9-7be0-49dc-bdb4-56c040237a61" }
                );

                context.SaveChanges();
            }
        }
    }
}