using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Domain.Foundation;
using SheridanStudentPortal.Domain.Foundation.Students;

namespace SheridanStudentPortal.Infrastructure.Persistence;

public sealed class PortalDbContext(DbContextOptions<PortalDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
	public DbSet<Student> Students => Set<Student>();
	public DbSet<Staff> StaffMembers => Set<Staff>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Student>(student =>
		{
			student.Property(row => row.Id).ValueGeneratedNever();
			student.Property(row => row.FirstName).HasMaxLength(100);
			student.Property(row => row.LastName).HasMaxLength(100);

			student.HasOne<IdentityUser>().WithOne().HasForeignKey<Student>(row => row.Id).OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<Staff>(staff =>
		{
			staff.Property(row => row.Id).ValueGeneratedNever();

			staff.HasOne<IdentityUser>().WithOne().HasForeignKey<Staff>(row => row.Id).OnDelete(DeleteBehavior.Restrict);
		});
	}
}