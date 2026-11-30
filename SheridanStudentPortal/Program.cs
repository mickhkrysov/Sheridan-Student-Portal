using Forum.Data;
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
		WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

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



		builder.Services.AddRazorPages();
		builder.Services.AddSignalR();

		string connectionString = builder.Configuration.GetConnectionString("SheridanPortal") ?? throw new InvalidOperationException("ConnectionStrings:SheridanPortal is required.");

		builder.Services.AddDbContext<PortalDbContext>(options => options.UseSqlServer(connectionString));

		builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
		{
			options.User.AllowedUserNameCharacters = "0123456789";
			options.Stores.MaxLengthForKeys = 128;
		}).AddEntityFrameworkStores<PortalDbContext>();

		builder.Services.ConfigureApplicationCookie(options =>
		{
			options.LoginPath = "/Account/Login";
			options.AccessDeniedPath = "/Account/AccessDenied";
		});

		builder.Services.AddAuthorization();

		WebApplication app = builder.Build();

		if(app.Environment.IsDevelopment())
			await PortalDataSeeder.SeedAsync(app.Services);
		// Initialize database
		using(var scope = app.Services.CreateScope())
		{
			var db = scope.ServiceProvider
				.GetRequiredService<ForumContext>();

			db.Database.EnsureCreated();
		}

		// Middleware
		app.UseHttpsRedirection();
		app.UseStaticFiles();

		if(!app.Environment.IsDevelopment())
		{
			app.UseExceptionHandler("/Error");
			app.UseHsts();
		}

		app.UseHttpsRedirection();
		app.UseRouting();
		app.UseAuthentication();
		app.UseAuthorization();

		app.MapStaticAssets();
		app.MapRazorPages().WithStaticAssets();
		app.MapHub<ScheduleBuilderHub>("/hubs/ScheduleBuilder").RequireAuthorization(new AuthorizeAttribute { Roles = "Student" });

		await app.RunAsync();
	}
}