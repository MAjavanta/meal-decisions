using MealDecisions.API.DataAccess;
using MealDecisions.API.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace MealDecisions.API.Endpoints;

public static class RecipesEndpoint
{

    public static void MapRecipes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/recipe");

        group.MapGet("/", GetAll);
    }

    private static async Task<Ok<List<Recipe>>> GetAll(RecipeDbContext db)
    {
        var recipes = await db.Recipes.ToListAsync();
        return TypedResults.Ok(recipes);
    }
}
