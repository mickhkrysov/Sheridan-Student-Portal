using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Infrastructure.Identity;
using SheridanStudentPortal.Infrastructure.Persistence;
using SheridanStudentPortal.Pages.ScheduleBuilder;

public partial class Program
{
	private static async Task Main(string[] args)
	{
		WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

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