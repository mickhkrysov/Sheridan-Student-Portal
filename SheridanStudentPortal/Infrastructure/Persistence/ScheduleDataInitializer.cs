// Author: Aybars Ay
// Populates the database with the initial course catalogue.

using Forum.Data;
using Microsoft.EntityFrameworkCore;

namespace SheridanStudentPortal.Infrastructure.Persistence
{
	public static class ScheduleDataInitializer
	{
		/// <summary>Populates the course catalogue if it is empty.</summary>
		public static async Task InitializeAsync(ForumContext db)
		{
			if(await db.ScheduleCourses.AnyAsync())
				return;

			db.ScheduleCourses.AddRange(ScheduleSeedData.CreateCourses());

			await db.SaveChangesAsync();
		}
	}
}