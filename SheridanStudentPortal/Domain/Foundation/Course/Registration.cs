// Author: Aybars Ay
// Associates a student with a registered course section.

namespace SheridanStudentPortal.Domain.Foundation.Course
{
	public class Registration
	{
		public int Id { get; set; }
		public int UserId { get; set; }
		public string CourseId { get; set; } = "";
		public string CourseSectionId { get; set; } = "";

		public CourseSection Section { get; set; } = null!;
	}
}