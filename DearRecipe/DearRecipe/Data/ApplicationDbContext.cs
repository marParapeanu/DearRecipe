using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DearRecipe.Models;

namespace DearRecipe.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Recipe> Recipes => Set<Recipe>();
        public DbSet<RecipeMedia> RecipeMedia => Set<RecipeMedia>();
        public DbSet<Vote> Votes => Set<Vote>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            builder.Entity<Recipe>()
                .HasOne(r => r.Category)
                .WithMany(c => c.Recipes)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Recipe>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RecipeMedia>()
                .HasOne(m => m.Recipe)
                .WithMany(r => r.Media)
                .HasForeignKey(m => m.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<Vote>()
                .HasKey(v => new { v.UserId, v.RecipeId });

            builder.Entity<Vote>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Vote>()
                .HasOne(v => v.Recipe)
                .WithMany(r => r.Votes)
                .HasForeignKey(v => v.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Breakfast" },
                new Category { Id = 2, Name = "Main course" },
                new Category { Id = 3, Name = "Soup" },
                new Category { Id = 4, Name = "Salad" },
                new Category { Id = 5, Name = "Appetizer" },
                new Category { Id = 6, Name = "Snack" },
                new Category { Id = 7, Name = "Dessert" },
                new Category { Id = 8, Name = "Baking" },
                new Category { Id = 9, Name = "Drinks" }
            );
        }
    }
}
