using MealDecisions.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace MealDecisions.API.DataAccess;

public static class DataSeeder
{
    public static async Task SeedData(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<RecipeDbContext>();

        if (!await dbContext.Recipes.AnyAsync())
        {
            var recipes = new List<Recipe>()
            {
                new() { Name = "TikTok Pasta" },
                new() { Name = "Gochujang Mac and Cheese" }
            };

            await dbContext.Recipes.AddRangeAsync(recipes);
            await dbContext.SaveChangesAsync();
        }

    }
}