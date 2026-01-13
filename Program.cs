using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using MvcMovie.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register the database context with Dependency Injection
// Use SQLite in Development and SQL Server in Production
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<MvcMovieContext>(options =>
        options.UseSqlite(
            builder.Configuration.GetConnectionString("MvcMovieContext")
            ?? throw new InvalidOperationException(
                "Connection string 'MvcMovieContext' not found."
            )));
}
else
{
    builder.Services.AddDbContext<MvcMovieContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("ProductionMvcMovieContext")
            ?? throw new InvalidOperationException(
                "Connection string 'ProductionMvcMovieContext' not found."
            )));
}

// Add MVC services (enables controllers, views, and Tag Helpers)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configure default MVC route
// Example: /Movies/Edit/4 → MoviesController.Edit(id = 4)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
