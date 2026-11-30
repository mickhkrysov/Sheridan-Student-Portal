using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Infrastructure.Persistence;

namespace SheridanStudentPortal.Pages.ScheduleBuilder;

[Authorize(Roles = "Student")]
public sealed class ScheduleBuilderModel(UserManager<IdentityUser> users, PortalDbContext db) : PageModel
{
	public PlannerStudentViewModel Student { get; private set; } = null!;

	public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
	{
		string? accountId = users.GetUserId(User);

		if(accountId is null)
			return Challenge();

		PlannerStudentViewModel? student = await db.Students
			.Where(row => row.Id == accountId)
			.Select(row => new PlannerStudentViewModel(row.FirstName, row.LastName))
			.SingleOrDefaultAsync(cancellationToken);

		if(student is null)
			return Forbid();

		Student = student;
		return Page();
	}
}

public sealed record PlannerStudentViewModel(string FirstName, string LastName);