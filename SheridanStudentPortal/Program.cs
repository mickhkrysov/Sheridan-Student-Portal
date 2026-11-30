using Forum.Data;
using Forum.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Register Razor Pages and MVC
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

// Forum view locations
builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.ViewLocationFormats.Add(
        "/Forum/Views/{1}/{0}.cshtml");

    options.ViewLocationFormats.Add(
        "/Forum/Views/Shared/{0}.cshtml");
});

// Forum database
builder.Services.AddDbContext<ForumContext>(options =>
    options.UseSqlite("Data Source=forum.db"));

// Forum services
builder.Services.AddScoped<DiscussionService>();
builder.Services.AddScoped<IDiscussionService, DiscussionService>();
builder.Services.AddScoped<PartnerMatchingService>();
builder.Services.AddScoped<PetitionService>();
builder.Services.AddScoped<FileService>();

// Authentication
// Keep your existing authentication registration here.

// Build application


builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ForumContext>();

    db.Database.EnsureCreated();
}

// Middleware
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Post}/{action=Index}/{id?}");

app.MapControllers();
app.MapRazorPages();

app.Run();