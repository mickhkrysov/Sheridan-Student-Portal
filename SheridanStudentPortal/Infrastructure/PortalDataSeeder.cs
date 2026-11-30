using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SheridanStudentPortal.Domain.Foundation;
using SheridanStudentPortal.Domain.Foundation.Students;
using SheridanStudentPortal.Infrastructure.Persistence;

namespace SheridanStudentPortal.Infrastructure.Identity;

internal static class PortalDataSeeder
{
	public static async Task SeedAsync(IServiceProvider services)
	{
		const string password = "Aa+12345";

		Staff staff = new() { Id = "100000001", FirstName = "Admin", LastName = "User" };

		List<Student> students =
		[
			new Student { Id = "100000002", FirstName = "John", LastName = "Smith" },
			new Student { Id = "100000003", FirstName = "Jane", LastName = "Doe" }
		];

		await using AsyncServiceScope scope = services.CreateAsyncScope();
		PortalDbContext db = scope.ServiceProvider.GetRequiredService<PortalDbContext>();
		UserManager<IdentityUser> users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
		RoleManager<IdentityRole> roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

		await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

		if(!await roles.RoleExistsAsync("Staff"))
			RequireSuccess(await roles.CreateAsync(new IdentityRole("Staff")));

		if(!await roles.RoleExistsAsync("Student"))
			RequireSuccess(await roles.CreateAsync(new IdentityRole("Student")));

		if(await CreateAccountIfMissingAsync(staff.Id, "Staff"))
			db.StaffMembers.Add(staff);

		for(int i = 0 ; i < students.Count ; i++)
		{
			Student student = students[i];

			if(await CreateAccountIfMissingAsync(student.Id, "Student"))
				db.Students.Add(student);
		}

		// Add course seeding here.

		await db.SaveChangesAsync();
		await transaction.CommitAsync();

		async Task<bool> CreateAccountIfMissingAsync(string userId, string role)
		{
			IdentityUser? existingAccount = await users.FindByIdAsync(userId);

			if(existingAccount is not null)
			{
				bool hasProfile = role == "Student"
					? await db.Students.AnyAsync(student => student.Id == userId)
					: await db.StaffMembers.AnyAsync(staffMember => staffMember.Id == userId);

				if(existingAccount.UserName != userId || !await users.IsInRoleAsync(existingAccount, role) || !hasProfile)
					throw new InvalidOperationException($"Seed ID {userId} is already in use without the expected {role} account and profile.");

				return false;
			}

			if(await users.FindByNameAsync(userId) is not null)
				throw new InvalidOperationException($"Seed ID {userId} is already used as a sign-in ID by another account.");

			IdentityUser account = new() { Id = userId, UserName = userId };

			RequireSuccess(await users.CreateAsync(account, password));
			RequireSuccess(await users.AddToRoleAsync(account, role));

			return true;
		}
	}

	private static void RequireSuccess(IdentityResult result)
	{
		if(!result.Succeeded)
			throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
	}
}