// Author: Aybars Ay
// Holds the course sections to display on the weekly schedule.

using SheridanStudentPortal.Domain.Foundation.Course;

namespace SheridanStudentPortal.Pages.ScheduleBuilder
{
	public class WeeklyScheduleViewModel
	{
		public List<Course> Courses { get; set; } = new();
		public List<CourseSection> RegisteredSections { get; set; } = new();
		public List<CourseSection> SelectedSections { get; set; } = new();
	}
}