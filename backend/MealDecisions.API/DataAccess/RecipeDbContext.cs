using MealDecisions.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace MealDecisions.API.DataAccess;

public class RecipeDbContext(DbContextOptions<RecipeDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipes => Set<Recipe>();
}