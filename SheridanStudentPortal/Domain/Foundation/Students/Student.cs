namespace SheridanStudentPortal.Domain.Foundation.Students
{
	public sealed class Student
	{
		public required string Id { get; init; }
		public required string FirstName { get; set; }
		public required string LastName { get; set; }
	}
}