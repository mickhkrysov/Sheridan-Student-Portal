namespace SheridanStudentPortal.Domain.Foundation
{
	public sealed class Staff
	{
		public required string Id { get; init; }
		public required string FirstName { get; set; }
		public required string LastName { get; set; }
	}
}