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

		/// <summary>Checks whether the account belongs to a student.</summary>
		public async Task<bool> IsStudentAsync(int userId)
		{
			return await _db.Users.AnyAsync(user => user.Id == userId && user.Role == "Student");
		}

		/// <summary>Loads the complete course catalogue in deterministic order.</summary>
		public async Task<List<Course>> GetCoursesAsync()
		{
			List<Course> courses = await _db.ScheduleCourses.AsNoTracking()
				.OrderBy(course => course.Id)
				.Include(course => course.Sections)
				.ThenInclude(option => option.TimeSlots)
				.ToListAsync();

			foreach(Course course in courses)
			{
				course.Sections.Sort((first, second) => first.OptionNumber.CompareTo(second.OptionNumber));

				foreach(CourseSection option in course.Sections)
				{
					option.TimeSlots.Sort((first, second) => string.CompareOrdinal(first.Id, second.Id));
				}
			}

			return courses;
		}

		/// <summary>Loads a user's registered options with all their meetings.</summary>
		public async Task<List<Registration>> GetRegistrationsAsync(int userId)
		{
			List<Registration> registrations = await _db.ScheduleRegistrations.AsNoTracking()
				.Where(registration => registration.UserId == userId)
				.OrderBy(registration => registration.CourseId)
				.Include(registration => registration.Section)
				.ThenInclude(option => option.TimeSlots)
				.ToListAsync();

			foreach(Registration registration in registrations)
			{
				registration.Section.TimeSlots.Sort((first, second) => string.CompareOrdinal(first.Id, second.Id));
			}

			return registrations;
		}
	}
}