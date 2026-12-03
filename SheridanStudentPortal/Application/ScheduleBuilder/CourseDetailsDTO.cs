// Author: Aybars Ay
// Holds the course details, options and meetings returned by the API.

namespace SheridanStudentPortal.Application.ScheduleBuilder
{
	public class CourseDetailsDto
	{
		public string Id { get; set; } = "";
		public string Code { get; set; } = "";
		public string Name { get; set; } = "";
		public string Term { get; set; } = "Winter 2027";

		public List<SectionDetailsDto> Sections { get; set; } = new();
	}

	public class SectionDetailsDto
	{
		public string Id { get; set; } = "";
		public int OptionNumber { get; set; }
		public bool IsOpen { get; set; }

		public List<MeetingDetailsDto> TimeSlots { get; set; } = new();
	}

	public class MeetingDetailsDto
	{
		public string Day { get; set; } = "";
		public int StartHour { get; set; }
		public int EndHour { get; set; }
		public string Room { get; set; } = "";
	}
}