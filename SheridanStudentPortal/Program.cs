using Forum.Data;
using Forum.Models;
using Forum.Services;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Application.ScheduleBuilder;
using SheridanStudentPortal.Domain.Schedule;
using SheridanStudentPortal.Infrastructure.Persistence;

namespace SheridanStudentPortal;

public class Program
{
	/// <summary>Configures and starts the portal application.</summary>
	private static async Task Main(string[] args)
	{
		WebApplicationBuilder builder =
			WebApplication.CreateBuilder(args);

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

		// SQLite database
		builder.Services.AddDbContext<ForumContext>(options =>
			options.UseSqlite("Data Source=SheridanPortal.db;Foreign Keys=True"));

		// Mik - Discussion Forum services
		builder.Services.AddScoped<DiscussionService>();

		builder.Services.AddScoped<
			IDiscussionService, DiscussionService>();

		builder.Services.AddScoped<PartnerMatchingService>();
		builder.Services.AddScoped<PetitionService>();
		builder.Services.AddScoped<FileService>();

		// Kharag - Notes and Feedback services
		builder.Services.AddScoped<NoteService>();
		builder.Services.AddScoped<FeedbackService>();
		builder.Services.AddScoped<FeedbackSummaryService>();
		builder.Services.AddScoped<CourseRecommendationService>();
		builder.Services.AddScoped<CourseInformationService>();

		// Aybars Ay - Schedule Builder services
		builder.Services.AddScoped<ScheduleQueries>();
		builder.Services.AddTransient<ScheduleGenerator>();
		builder.Services.AddScoped<RegistrationService>();

		// Cookie authentication
		builder.Services
			.AddAuthentication(
				CookieAuthenticationDefaults.AuthenticationScheme)
			.AddCookie(options =>
			{
				options.LoginPath = "/Account/Login";
				options.AccessDeniedPath = "/Account/AccessDenied";
			});

		// Authorization
		builder.Services.AddAuthorization();

		// Password hashing
		builder.Services.AddScoped<
			IPasswordHasher<User>,
			PasswordHasher<User>>();

		// Build application
		WebApplication app = builder.Build();

		// Initialize SQLite database
		using(IServiceScope scope = app.Services.CreateScope())
		{
			ForumContext db = scope.ServiceProvider.GetRequiredService<ForumContext>();

			await db.Database.EnsureCreatedAsync();
			await ScheduleSeedData.InitializeAsync(db);
		}

		// Error handling
		if(!app.Environment.IsDevelopment())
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

		// First page - Login
		app.MapGet("/", () =>
			Results.Redirect("/Account/Login"));

		// Razor Pages
		app.MapRazorPages().WithStaticAssets();

		// MVC routing
		app.MapControllerRoute(
			name: "default",
			pattern: "{controller}/{action=Index}/{id?}");

		// Web API routing
		app.MapControllers();

		// Launch application
		await app.RunAsync();
	}
}