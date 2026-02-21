using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Data;

// Create web application builder
var builder = WebApplication.CreateBuilder(args);

// Register Razor Pages services
builder.Services.AddRazorPages();

// Configure database context with SQLite
// Connection string retrieved from appsettings.json or defaults to MovieCollection.db
builder.Services.AddDbContext<MovieContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MovieContext") ?? "Data Source=MovieCollection.db"));

// Build the application
var app = builder.Build();

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    // Use custom error handler in production
    app.UseExceptionHandler("/Error");
    // Enable HTTP Strict Transport Security (HSTS)
    app.UseHsts();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Enable static file serving (CSS, JS, images)
app.UseStaticFiles();

// Enable routing
app.UseRouting();

// Enable authorization middleware
app.UseAuthorization();

// Map Razor Pages endpoints
app.MapRazorPages();

// Run the application
app.Run();
