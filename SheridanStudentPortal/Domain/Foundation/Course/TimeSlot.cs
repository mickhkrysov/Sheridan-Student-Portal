// Author: Aybars Ay
// Holds the weekly time and location of a class.

namespace SheridanStudentPortal.Domain.Foundation.Course
{
	public class TimeSlot
	{
		public string Id { get; set; } = "";
		public string CourseSectionId { get; set; } = "";

		public DayOfWeek Day { get; set; }
		public int StartHour { get; set; }
		public int EndHour { get; set; }
		public string Room { get; set; } = "";
	}
}