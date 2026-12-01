namespace SheridanStudentPortal.Domain.Foundation.Course
{
	public class TimeSlot(DateTime start, DateTime end)
	{
		public DateTime? Start { get; set; } = start;
		public DateTime? End { get; set; } = end;
	}
}