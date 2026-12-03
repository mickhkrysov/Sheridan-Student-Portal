// Author: Aybars Ay
// Generates and manages the student's course schedule.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SheridanStudentPortal.Application.ScheduleBuilder;
using SheridanStudentPortal.Domain.Foundation.Course;
using SheridanStudentPortal.Domain.Schedule;
using System.Security.Claims;

namespace SheridanStudentPortal.Pages.ScheduleBuilder
{
	[Authorize(Roles = "Student")]
	public class IndexModel : PageModel
	{
		/// <summary>Loads the courses and registrations.</summary>
		private readonly ScheduleQueries _queries;

		/// <summary>Generates schedules and checks section compatibility.</summary>
		private readonly ScheduleGenerator _generator;

		/// <summary>Handles registration changes.</summary>
		private readonly RegistrationService _registrationService;

		[BindProperty]
		public List<string> SelectedCourseIds { get; set; } = new();

		[BindProperty]
		public List<string> SelectedSectionIds { get; set; } = new();

		[BindProperty]
		public List<int> BlockedHours { get; set; } = new();

		[BindProperty]
		public int ResultIndex { get; set; }

		[BindProperty]
		public string? PreviewPreferences { get; set; }

		public string CurrentPreferences => string.Join(",", SelectedCourseIds.OrderBy(id => id, StringComparer.Ordinal)) +
			"|" + string.Join(",", BlockedHours.OrderBy(hour => hour));

		public List<Registration> Registrations { get; private set; } = new();

		public CourseSection? PreviewSection { get; private set; }

		public int ResultCount { get; private set; }
		public string Error { get; private set; } = "";

		public List<Course> Courses { get; private set; } = new();
		public List<CourseSection> RegisteredSections { get; private set; } = new();
		public List<CourseSection> SelectedSections { get; private set; } = new();

		/// <summary>Initializes the required services.</summary>
		public IndexModel(ScheduleQueries queries, ScheduleGenerator generator,
			RegistrationService registrationService)
		{
			_queries = queries;
			_generator = generator;
			_registrationService = registrationService;
		}

		/// <summary>Loads the schedule builder.</summary>
		public async Task<IActionResult> OnGetAsync()
		{
			if(!await LoadAsync())
			{
				return Forbid();
			}

			return Page();
		}

		/// <summary>Generates schedules and navigates between the results.</summary>
		public async Task<IActionResult> OnPostGenerateAsync(int direction)
		{
			if(!await LoadAsync())
			{
				return Forbid();
			}

			List<Course> courses = GetSelectedCourses();

			List<(DayOfWeek Day, int Hour)> blocked = new();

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

			List<TimeSlot> occupied = RegisteredSections
				.SelectMany(option => option.TimeSlots).ToList();

			List<List<CourseSection>> schedules = _generator.Generate(courses, occupied, blocked);

			ResultCount = schedules.Count;

			if(ResultCount == 0)
			{
				Error = "No compatible schedules found. Change your courses or excluded hours.";
				ResultIndex = 0;
				return Page();
			}

			if(direction == 0 || PreviewPreferences != CurrentPreferences)
			{
				ResultIndex = 0;
			}
			else
			{
				ResultIndex = Math.Clamp(ResultIndex, 0, ResultCount - 1);
				ResultIndex += direction;
				ResultIndex = Math.Clamp(ResultIndex, 0, ResultCount - 1);
			}

			SelectedSections = schedules[ResultIndex];

			return Page();
		}

		/// <summary>Registers the currently selected schedule.</summary>
		public async Task<IActionResult> OnPostRegisterAsync()
		{
			if(!TryGetUserId(out int userId))
			{
				return Forbid();
			}

			List<(DayOfWeek Day, int Hour)> blocked = new();

			if(!ModelState.IsValid || !TryReadBlockedHours(blocked))
			{
				return await CompleteChangeAsync(false, "Invalid course selection or excluded hours.");
			}

			if(PreviewPreferences != CurrentPreferences)
			{
				return await CompleteChangeAsync(false, "Your preferences have changed. Generate a new schedule before registering.");
			}

			(bool success, string message) = await _registrationService.RegisterAsync(userId,
				SelectedCourseIds, SelectedSectionIds, blocked);

			return await CompleteChangeAsync(success, message);
		}

		/// <summary>Displays another section without changing the registration.</summary>
		public async Task<IActionResult> OnPostPreviewSwapAsync(int registrationId, string sectionId)
		{
			if(!await LoadAsync())
			{
				return Forbid();
			}

			ResultIndex = 0;

			if(!ModelState.IsValid)
			{
				Error = "Invalid section selection.";
				return Page();
			}

			Registration? registration = Registrations.Find(item => item.Id == registrationId);

			if(registration is null)
			{
				Error = "Registration not found.";
				return Page();
			}

			Course? course = Courses.Find(item => item.Id == registration.CourseId);

			CourseSection? option = course?.Sections.Find(item => item.Id == sectionId);

			if(option is null || !option.IsOpen || option.Id == registration.CourseSectionId)
			{
				Error = "Invalid or unavailable section.";
				return Page();
			}

			PreviewSection = option;

			RegisteredSections.Remove(registration.Section);

			List<TimeSlot> occupied = RegisteredSections
				.SelectMany(item => item.TimeSlots).ToList();

			if(!_generator.CanAddSection(option, occupied, new()))
			{
				Error = "The selected section conflicts with your registered schedule.";
			}

			SelectedSections.Add(option);

			return Page();
		}

		/// <summary>Swaps the registered course section.</summary>
		public async Task<IActionResult> OnPostSwapAsync(int registrationId, string? sectionId)
		{
			if(!TryGetUserId(out int userId))
			{
				return Forbid();
			}

			if(!ModelState.IsValid)
			{
				return await CompleteChangeAsync(false, "Invalid section selection.");
			}

			(bool success, string message) = await _registrationService.SwapAsync(userId, registrationId, sectionId);

			return await CompleteChangeAsync(success, message);
		}

		/// <summary>Drops the selected registered course.</summary>
		public async Task<IActionResult> OnPostDropAsync(int registrationId, List<int>? confirmedDropIds)
		{
			if(!TryGetUserId(out int userId))
			{
				return Forbid();
			}

			if(!ModelState.IsValid || confirmedDropIds?.Contains(registrationId) != true)
			{
				return await CompleteChangeAsync(false, "Confirm the course drop before continuing.");
			}

			(bool success, string message) = await _registrationService.DropAsync(userId, registrationId);

			return await CompleteChangeAsync(success, message);
		}

		/// <summary>Toggles the excluded hours of a day.</summary>
		public async Task<IActionResult> OnPostToggleDayAsync(int day)
		{
			if(!await LoadAsync())
			{
				return Forbid();
			}

			List<(DayOfWeek Day, int Hour)> blocked = new();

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

		/// <summary>Dismisses the warning or cancels the current preview.</summary>
		public async Task<IActionResult> OnPostDismissAsync()
		{
			if(!await LoadAsync())
			{
				return Forbid();
			}

			ResultIndex = 0;

			return Page();
		}

		/// <summary>Displays the result of a registration change.</summary>
		private async Task<IActionResult> CompleteChangeAsync(bool success, string message)
		{
			if(success)
			{
				TempData["RegistrationMessage"] = message;

				return RedirectToPage("/ScheduleBuilder/Index");
			}

			if(!await LoadAsync())
			{
				return Forbid();
			}

			Error = message;
			ResultIndex = 0;

			return Page();
		}

		/// <summary>Gets the ID of the authenticated account.</summary>
		private bool TryGetUserId(out int userId)
		{
			return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
		}

		/// <summary>Loads the catalogue and the student's registrations.</summary>
		private async Task<bool> LoadAsync()
		{
			if(!TryGetUserId(out int userId) ||
				!await _queries.IsStudentAsync(userId))
			{
				return false;
			}

			Courses = await _queries.GetCoursesAsync();

			Registrations = await _queries.GetRegistrationsAsync(userId);

			RegisteredSections = Registrations
				.Select(registration => registration.Section).ToList();

			return true;
		}

		/// <summary>Gets the selected courses that are not already registered.</summary>
		private List<Course> GetSelectedCourses()
		{
			return Courses
				.Where(course => SelectedCourseIds.Contains(course.Id) &&
					!Registrations.Any(registration => registration.CourseId == course.Id))
				.ToList();
		}

		/// <summary>Checks whether a meeting overlaps the opposite timetable collection.</summary>
		public bool HasConflict(TimeSlot slot, bool registered)
		{
			List<CourseSection> otherSections = registered ? SelectedSections : RegisteredSections;

			foreach(CourseSection option in otherSections)
			{
				foreach(TimeSlot other in option.TimeSlots)
				{
					if(_generator.Overlaps(slot, other))
					{
						return true;
					}
				}
			}

			return false;
		}

		/// <summary>Toggles all hours of the selected day.</summary>
		private void ToggleDay(int day)
		{
			bool allBlocked = true;

			for(int hour = 8 ; hour < 22 ; hour++)
			{
				if(!BlockedHours.Contains(day * 100 + hour))
				{
					allBlocked = false;
					break;
				}
			}

			for(int hour = 8 ; hour < 22 ; hour++)
			{
				int value = day * 100 + hour;

				if(allBlocked)
				{
					BlockedHours.Remove(value);
				}
				else if(!BlockedHours.Contains(value))
				{
					BlockedHours.Add(value);
				}
			}
		}

		/// <summary>Converts the posted day/hour values into blocked time slots.</summary>
		private bool TryReadBlockedHours(List<(DayOfWeek Day, int Hour)> blocked)
		{
			// Each value consists of the day followed by the two-digit hour (e.g. 108).
			foreach(int value in BlockedHours)
			{
				int day = value / 100;
				int hour = value % 100;

				if(day < 1 || day > 5 || hour < 8 || hour > 21)
				{
					return false;
				}

				if(blocked.Contains(((DayOfWeek)day, hour)))
				{
					return false;
				}

				blocked.Add(((DayOfWeek)day, hour));
			}

			return true;
		}
	}
}