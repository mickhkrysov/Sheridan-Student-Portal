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
			List<Course> courses = await _db.ScheduleCourses.AsNoTracking()
				.Include(course => course.Sections)
				.ThenInclude(section => section.TimeSlots)
				.ToListAsync();

			courses.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

			foreach(Course course in courses)
			{
				course.Sections.Sort((a, b) => a.OptionNumber.CompareTo(b.OptionNumber));

				foreach(CourseSection section in course.Sections)
					section.TimeSlots.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
			}

			return courses;
		}

		/// <summary>Loads a user's registered options with all their meetings.</summary>
		public async Task<List<Registration>> GetRegistrationsAsync(int userId)
		{
			List<Registration> registrations = await _db.ScheduleRegistrations.AsNoTracking()
				.Where(registration => registration.UserId == userId)
				.Include(registration => registration.Section)
				.ThenInclude(section => section.TimeSlots)
				.ToListAsync();

			registrations.Sort((a, b) => string.CompareOrdinal(a.CourseId, b.CourseId));

			foreach(Registration registration in registrations)
				registration.Section.TimeSlots.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

			return registrations;
		}
	}
}