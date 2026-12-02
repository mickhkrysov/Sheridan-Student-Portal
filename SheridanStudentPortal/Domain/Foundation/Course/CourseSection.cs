// Author: Aybars Ay
// Groups all the time slots of a selectable course section.

namespace SheridanStudentPortal.Domain.Foundation.Course
{
	public class CourseSection
	{
		public string Id { get; set; } = "";
		public string CourseId { get; set; } = "";

		public int OptionNumber { get; set; }
		public bool IsOpen { get; set; }

		public List<TimeSlot> TimeSlots { get; set; } = new();
	}
}