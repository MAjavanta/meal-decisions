using MealDecisions.API.DataAccess;
using MealDecisions.API.Endpoints;
using Microsoft.EntityFrameworkCore;

const string WEB_FRONTEND = "ReactAppFrontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RecipeDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Database"));
});
builder.Services.AddCors(opt =>
{
    opt.AddPolicy(name: WEB_FRONTEND,
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:5173");
                    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    await DataSeeder.SeedData(app.Services);
}
app.UseHttpsRedirection();

app.MapRecipes();
app.UseCors(WEB_FRONTEND);

app.Run();
