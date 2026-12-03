// Author: Aybars Ay
// Handles registration, swapping and dropping of course sections.

using Forum.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SheridanStudentPortal.Domain.Foundation.Course;
using SheridanStudentPortal.Domain.Schedule;
using System.Data;

namespace SheridanStudentPortal.Application.ScheduleBuilder
{
	public class RegistrationService
	{
		/// <summary>Provides access to the portal database.</summary>
		private readonly ForumContext _db;

		/// <summary>Loads the courses and registrations.</summary>
		private readonly ScheduleQueries _queries;

		/// <summary>Checks the compatibility of course sections.</summary>
		private readonly ScheduleGenerator _generator;

		/// <summary>Initializes the required services.</summary>
		public RegistrationService(ForumContext db, ScheduleQueries queries, ScheduleGenerator generator)
		{
			_db = db;
			_queries = queries;
			_generator = generator;
		}

		/// <summary>Registers the selected sections if all of them are compatible.</summary>
		public async Task<(bool Success, string Message)> RegisterAsync(int userId,
			List<string> courseIds, List<string> sectionIds,
			List<(DayOfWeek Day, int Hour)> blockedHours)
		{
			List<string> remainingCourses = new(courseIds);

			if(courseIds.Count == 0 || courseIds.Distinct().Count() != courseIds.Count ||
				courseIds.Count != sectionIds.Count)
			{
				return (false, "Invalid course or section selection.");
			}

			try
			{
				await using IDbContextTransaction transaction =
					await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

				if(!await _queries.IsStudentAsync(userId))
				{
					return (false, "Invalid student account.");
				}

				List<CourseSection> sections = await _db.ScheduleSections.AsNoTracking()
					.Where(option => sectionIds.Contains(option.Id))
					.Include(option => option.TimeSlots).ToListAsync();

				List<Registration> registrations = await _queries.GetRegistrationsAsync(userId);
				List<TimeSlot> occupied = registrations.SelectMany(registration => registration.Section.TimeSlots).ToList();

				List<Registration> newRegistrations = new();

				foreach(string sectionId in sectionIds)
				{
					CourseSection? section = sections.Find(section => section.Id == sectionId);

					if(section is null || !remainingCourses.Remove(section.CourseId))
					{
						return (false, "Invalid course or section selection.");
					}

					if(registrations.Any(registration => registration.CourseId == section.CourseId))
					{
						return (false, "One or more selected courses are already registered.");
					}

					if(!section.IsOpen)
					{
						return (false, "One or more selected sections are no longer available.");
					}

					if(!_generator.CanAddSection(section, occupied, blockedHours))
					{
						return (false, "One or more selected sections conflict with your schedule or excluded hours.");
					}

					newRegistrations.Add(new Registration
					{
						UserId = userId,
						CourseId = section.CourseId,
						CourseSectionId = section.Id
					});

					occupied.AddRange(section.TimeSlots);
				}

				_db.ScheduleRegistrations.AddRange(newRegistrations);

				await _db.SaveChangesAsync();
				await transaction.CommitAsync();

				return (true, "Your selected courses have been registered successfully.");
			}
			catch(Exception exception) when(exception is DbUpdateException || exception is SqliteException)
			{
				_db.ChangeTracker.Clear();

				return (false, "Unable to complete registration. Generate a new schedule and try again.");
			}
		}

		/// <summary>Drops a registered course.</summary>
		public Task<(bool Success, string Message)> DropAsync(int userId, int registrationId)
		{
			return ChangeRegistrationAsync(userId, registrationId, null);
		}

		/// <summary>Swaps a registered section with another section of the same course.</summary>
		public async Task<(bool Success, string Message)> SwapAsync(int userId, int registrationId, string? sectionId)
		{
			if(string.IsNullOrWhiteSpace(sectionId))
			{
				return (false, "Select a section to swap to.");
			}

			return await ChangeRegistrationAsync(userId, registrationId, sectionId);
		}

		/// <summary>Validates and persists a registration change.</summary>
		private async Task<(bool Success, string Message)> ChangeRegistrationAsync(int userId,
			int registrationId, string? sectionId)
		{
			try
			{
				await using IDbContextTransaction transaction =
					await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

				if(!await _queries.IsStudentAsync(userId))
				{
					return (false, "Invalid student account.");
				}

				Registration? registration = await _db.ScheduleRegistrations
					.SingleOrDefaultAsync(item => item.Id == registrationId && item.UserId == userId);

				if(registration is null)
				{
					return (false, "Registration not found.");
				}

				if(sectionId is null)
				{
					_db.ScheduleRegistrations.Remove(registration);
				}
				else
				{
					if(registration.CourseSectionId == sectionId)
					{
						return (false, "Select a different section.");
					}

					CourseSection? section = await _db.ScheduleSections.AsNoTracking()
						.Include(item => item.TimeSlots)
						.SingleOrDefaultAsync(item => item.Id == sectionId && item.CourseId == registration.CourseId);

					if(section is null)
					{
						return (false, "Invalid section selection.");
					}

					if(!section.IsOpen)
					{
						return (false, "The selected section is no longer available.");
					}

					List<Registration> registrations = await _queries.GetRegistrationsAsync(userId);

					List<TimeSlot> occupied = registrations
						.Where(item => item.Id != registration.Id)
						.SelectMany(item => item.Section.TimeSlots).ToList();

					if(!_generator.CanAddSection(section, occupied, new()))
					{
						return (false, "The selected section conflicts with your registered schedule.");
					}

					registration.CourseSectionId = section.Id;
				}

				await _db.SaveChangesAsync();
				await transaction.CommitAsync();

				if(sectionId is null)
				{
					return (true, "The course has been dropped successfully.");
				}

				return (true, "The course section has been swapped successfully.");
			}
			catch(Exception exception) when(exception is DbUpdateException || exception is SqliteException)
			{
				_db.ChangeTracker.Clear();

				return (false, "Unable to update your registration. Please try again.");
			}
		}
	}
}