// Author: Aybars Ay
// Loads the student's courses and generates schedule variations.

using Forum.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Application.ScheduleBuilder;
using SheridanStudentPortal.Domain.Foundation.Course;
using SheridanStudentPortal.Domain.Schedule;
using System.Security.Claims;

namespace SheridanStudentPortal.Pages.ScheduleBuilder
{
	[Authorize(Roles = "Student")]
	public class IndexModel : PageModel
	{
		/// <summary>Checks the student's account.</summary>
		private readonly ForumContext _db;

		/// <summary>Loads the courses and registrations.</summary>
		private readonly ScheduleQueries _queries;

		/// <summary>Generates schedule variations.</summary>
		private readonly ScheduleGenerator _generator;

		[BindProperty]
		public List<string> SelectedCourseIds { get; set; } = new();

		[BindProperty]
		public List<string> BlockedHours { get; set; } = new();

		[BindProperty]
		public int ResultIndex { get; set; }

		[BindProperty]
		public string? PreviewPreferences { get; set; }

		public string CurrentPreferences => string.Join(",", SelectedCourseIds.OrderBy(id => id, StringComparer.Ordinal)) +
			"|" + string.Join(",", BlockedHours.OrderBy(hour => hour, StringComparer.Ordinal));

		public int ResultCount { get; private set; }
		public string Error { get; private set; } = "";
		public WeeklyScheduleViewModel WeeklySchedule { get; private set; } = new();

		/// <summary>Initializes the required services.</summary>
		public IndexModel(ForumContext db, ScheduleQueries queries, ScheduleGenerator generator)
		{
			_db = db;
			_queries = queries;
			_generator = generator;
		}

		/// <summary>Loads the initial schedule builder.</summary>
		public async Task<IActionResult> OnGetAsync()
		{
			if(!await LoadAsync())
				return Forbid();

			return Page();
		}

		/// <summary>Generates schedules and navigates between the results.</summary>
		public async Task<IActionResult> OnPostGenerateAsync(int direction)
		{
			if(!await LoadAsync())
				return Forbid();

			List<Course> courses = GetSelectedCourses();

			HashSet<(DayOfWeek Day, int Hour)> blocked = new();

			if(!ModelState.IsValid || direction < -1 || direction > 1 ||
				courses.Count != SelectedCourseIds.Count || !TryReadBlockedHours(blocked))
			{
				Error = "Invalid course selection or excluded hours.";
				return Page();
			}

			if(courses.Count == 0)
			{
				Error = "Select at least one course to generate a schedule.";
				return Page();
			}

			List<TimeSlot> occupied = WeeklySchedule.RegisteredSections
				.SelectMany(section => section.TimeSlots).ToList();
			List<List<CourseSection>> schedules = _generator.Generate(courses, occupied, blocked);
			ResultCount = schedules.Count;

			if(ResultCount == 0)
			{
				Error = "No compatible schedules found. Change your courses or excluded hours.";
				ResultIndex = 0;
				return Page();
			}

			if(direction == 0 || PreviewPreferences != CurrentPreferences)
				ResultIndex = 0;
			else
			{
				ResultIndex = Math.Clamp(ResultIndex, 0, ResultCount - 1);
				ResultIndex = Math.Clamp(ResultIndex + direction, 0, ResultCount - 1);
			}

			WeeklySchedule.SelectedSections = schedules[ResultIndex];
			return Page();
		}

		/// <summary>Toggles the excluded hours of a day.</summary>
		public async Task<IActionResult> OnPostToggleDayAsync(int day)
		{
			if(!await LoadAsync())
				return Forbid();

			HashSet<(DayOfWeek Day, int Hour)> blocked = new();

			if(!ModelState.IsValid || day < 1 || day > 5 ||
				GetSelectedCourses().Count != SelectedCourseIds.Count || !TryReadBlockedHours(blocked))
			{
				Error = "Invalid course selection, day or excluded hours.";
				return Page();
			}

			ToggleDay(day);
			ResultIndex = 0;
			return Page();
		}

		/// <summary>Dismisses the current warning.</summary>
		public async Task<IActionResult> OnPostDismissAsync()
		{
			if(!await LoadAsync())
				return Forbid();

			ResultIndex = 0;
			return Page();
		}

		/// <summary>Loads the catalogue and the authenticated student's fixed sections.</summary>
		private async Task<bool> LoadAsync()
		{
			if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId) ||
				!await _db.Users.AnyAsync(user => user.Id == userId && user.Role == "Student"))
				return false;

			WeeklySchedule.Courses = await _queries.GetCoursesAsync();

			List<Registration> registrations = await _queries.GetRegistrationsAsync(userId);

			WeeklySchedule.RegisteredSections = registrations
				.Select(registration => registration.Section).ToList();

			return true;
		}

		/// <summary>Gets the selected courses that are not already registered.</summary>
		private List<Course> GetSelectedCourses()
		{
			return WeeklySchedule.Courses
				.Where(course => SelectedCourseIds.Contains(course.Id) &&
					!WeeklySchedule.RegisteredSections.Any(section => section.CourseId == course.Id))
				.ToList();
		}

		/// <summary>Toggles all hours of the selected day.</summary>
		private void ToggleDay(int day)
		{
			List<string> hours = new();

			for(int hour = 8 ; hour < 22 ; hour++)
				hours.Add($"{day}:{hour}");

			bool allBlocked = hours.All(hour => BlockedHours.Contains(hour));

			foreach(string hour in hours)
			{
				if(allBlocked)
					BlockedHours.Remove(hour);
				else if(!BlockedHours.Contains(hour))
					BlockedHours.Add(hour);
			}
		}

		/// <summary>Reads the selected hourly cells and rejects invalid values.</summary>
		private bool TryReadBlockedHours(HashSet<(DayOfWeek Day, int Hour)> blocked)
		{
			foreach(string value in BlockedHours)
			{
				string[] parts = (value ?? "").Split(':');

				if(parts.Length != 2 || !int.TryParse(parts[0], out int day) || !int.TryParse(parts[1], out int hour))
					return false;

				if(day < 1 || day > 5 || hour < 8 || hour > 21)
					return false;

				if(value != $"{day}:{hour}" || !blocked.Add(((DayOfWeek)day, hour)))
					return false;
			}

			return true;
		}
	}
}