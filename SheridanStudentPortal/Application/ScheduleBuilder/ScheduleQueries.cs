// Author: Aybars Ay
// Loads courses and existing registrations.

using Forum.Data;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Domain.Foundation.Course;

namespace SheridanStudentPortal.Application.ScheduleBuilder
{
	public class ScheduleQueries
	{
		/// <summary>Provides access to the existing portal database.</summary>
		private readonly ForumContext _db;

		/// <summary>Initializes the scheduling queries for the current database scope.</summary>
		public ScheduleQueries(ForumContext db)
		{
			_db = db;
		}

		/// <summary>Loads the complete course catalogue in deterministic order.</summary>
		public async Task<List<Course>> GetCoursesAsync()
		{
			return await _db.ScheduleCourses.AsNoTracking()
				.OrderBy(course => course.Id)
				.Include(course => course.Sections.OrderBy(section => section.OptionNumber))
				.ThenInclude(section => section.TimeSlots.OrderBy(slot => slot.Id))
				.ToListAsync();
		}

		/// <summary>Loads a user's registered options with all their meetings.</summary>
		public async Task<List<Registration>> GetRegistrationsAsync(int userId)
		{
			return await _db.ScheduleRegistrations.AsNoTracking()
				.Where(registration => registration.UserId == userId)
				.OrderBy(registration => registration.CourseId)
				.Include(registration => registration.Section)
				.ThenInclude(section => section.TimeSlots.OrderBy(slot => slot.Id))
				.ToListAsync();
		}
	}
}