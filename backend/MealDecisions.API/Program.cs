using MealDecisions.API.DataAccess;
using MealDecisions.API.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RecipeDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Database"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    await DataSeeder.SeedData(app.Services);
}
app.UseHttpsRedirection();

app.MapRecipes();

app.Run();
