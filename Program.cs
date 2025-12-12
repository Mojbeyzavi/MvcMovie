using Microsoft.EntityFrameworkCore;   // I need this for Entity Framework Core and UseSqlServer
using MvcMovie.Models;                // I need this to use MvcMovieContext and SeedData

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// This line adds MVC support (controllers + views) to my app.
builder.Services.AddControllersWithViews();

// Here I connect my DbContext (MvcMovieContext) to SQL Server.
// It uses the connection string named "MvcMovieContext" from appsettings.json.
builder.Services.AddDbContext<MvcMovieContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MvcMovieContext")
    )
);

var app = builder.Build();

// Configure the HTTP request pipeline.
// This part decides how the app handles requests (routing, errors, static files, etc.).
if (!app.Environment.IsDevelopment())
{
    // Show a friendly error page instead of detailed errors in production.
    app.UseExceptionHandler("/Home/Error");
    // Use HSTS for security in production.
    app.UseHsts();
}

// Redirect HTTP → HTTPS.
app.UseHttpsRedirection();

// This allows CSS, JS, images, etc., from wwwroot.
app.UseStaticFiles();

// Enable routing system.
app.UseRouting();

// Authorization middleware (not used much in Level 1 but part of the template).
app.UseAuthorization();

// Default routing: if no controller/action provided → go to Home/Index.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// -----------------------------------------------------------------------
// SEED DATA SECTION (Step 6)
// This code runs when the app starts and adds sample movies if DB is empty.
// -----------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // Call SeedData to add sample movies to the database (only if empty).
    SeedData.Initialize(services);
}

// Start the app and begin listening for requests.
app.Run();
