// Author: Aybars Ay
// Holds the course details, options and meetings returned by the API.

namespace SheridanStudentPortal.Application.ScheduleBuilder
{
	public class CourseDetailsDTO
	{
		public string Id { get; set; } = "";
		public string Code { get; set; } = "";
		public string Name { get; set; } = "";
		public string Term { get; set; } = "Winter 2027";

		public List<SectionDetailsDTO> Sections { get; set; } = new();
	}

	// Holds a course option and its meetings.
	public class SectionDetailsDTO
	{
		public string Id { get; set; } = "";
		public int OptionNumber { get; set; }
		public bool IsOpen { get; set; }

		public List<MeetingDetailsDTO> TimeSlots { get; set; } = new();
	}

	// Holds the time and location of a meeting.
	public class MeetingDetailsDTO
	{
		public string Day { get; set; } = "";
		public int StartHour { get; set; }
		public int EndHour { get; set; }
		public string Room { get; set; } = "";
	}
}