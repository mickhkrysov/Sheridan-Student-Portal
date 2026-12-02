// Author: Aybars Ay
// Holds the details and available sections of a course.

namespace SheridanStudentPortal.Domain.Foundation.Course
{
	public class Course
	{
		public string Id { get; set; } = "";
		public string Code { get; set; } = "";
		public string Name { get; set; } = "";

		public List<CourseSection> Sections { get; set; } = new();
	}
}