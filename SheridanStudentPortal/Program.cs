using Forum.Data;
using Forum.Models;
using Forum.Services;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;

using SheridanStudentPortal.Infrastructure.Identity;
using SheridanStudentPortal.Infrastructure.Persistence;
using SheridanStudentPortal.Pages.ScheduleBuilder;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        WebApplicationBuilder builder =
            WebApplication.CreateBuilder(args);

        // Register Razor Pages, MVC and SignalR
        builder.Services.AddRazorPages();
        builder.Services.AddControllersWithViews();
        builder.Services.AddSignalR();

        // Forum view locations
        builder.Services.Configure<RazorViewEngineOptions>(options =>
        {
            options.ViewLocationFormats.Add(
                "/Forum/Views/{1}/{0}.cshtml");

            options.ViewLocationFormats.Add(
                "/Forum/Views/Shared/{0}.cshtml");
        });

        // Forum database - SQL Server
        string forumConnection = builder.Configuration
            .GetConnectionString("ForumConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:ForumConnection is required.");

        builder.Services.AddDbContext<ForumContext>(options =>
            options.UseSqlServer(forumConnection));

        // Forum services
        builder.Services.AddScoped<DiscussionService>();

        builder.Services.AddScoped<
            IDiscussionService, DiscussionService>();

        builder.Services.AddScoped<PartnerMatchingService>();
        builder.Services.AddScoped<PetitionService>();
        builder.Services.AddScoped<FileService>();

        builder.Services.AddScoped<NoteService>();
        builder.Services.AddScoped<FeedbackService>();
        builder.Services.AddScoped<FeedbackSummaryService>();
        builder.Services.AddScoped<CourseRecommendationService>();
        builder.Services.AddScoped<CourseInformationService>();
        // Main student portal database - SQL Server
        string connectionString = builder.Configuration
            .GetConnectionString("SheridanPortal")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:SheridanPortal is required.");

        builder.Services.AddDbContext<PortalDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Main portal identity
        builder.Services.AddIdentity<IdentityUser, IdentityRole>(
            options =>
            {
                options.User.AllowedUserNameCharacters =
                    "0123456789";

                options.Stores.MaxLengthForKeys = 128;
            })
            .AddEntityFrameworkStores<PortalDbContext>();

        // Main portal authentication cookie
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
        });

        // Forum authentication cookie
        builder.Services.AddAuthentication()
            .AddCookie(
                CookieAuthenticationDefaults.AuthenticationScheme,
                options =>
                {
                    options.LoginPath = "/Account/Login";

                    options.AccessDeniedPath =
                        "/Account/AccessDenied";
                });

        // Authorization
        builder.Services.AddAuthorization();

        // Forum password hashing
        builder.Services.AddScoped<
            IPasswordHasher<Forum.Models.User>,
            PasswordHasher<Forum.Models.User>>();

        // Build application
        WebApplication app = builder.Build();

        // Initialize main portal database
        if (app.Environment.IsDevelopment())
        {
            await PortalDataSeeder.SeedAsync(app.Services);
        }

        // Initialize forum database
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<ForumContext>();

            await db.Database.MigrateAsync();
        }

        // Error handling
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        // Middleware
        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        // Static assets
        app.MapStaticAssets();

        // Razor Pages
        app.MapRazorPages().WithStaticAssets();

        // MVC controller routing
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Account}/{action=Login}/{id?}");

        // Web API routing
        app.MapControllers();

        // Schedule Builder SignalR
        app.MapHub<ScheduleBuilderHub>(
            "/hubs/ScheduleBuilder")
            .RequireAuthorization(
                new AuthorizeAttribute
                {
                    Roles = "Student"
                });

        // Launch application
        await app.RunAsync();
    }
}