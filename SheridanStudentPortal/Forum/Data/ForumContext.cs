//Iaroslava Krysova
using Forum.Models;
using Microsoft.EntityFrameworkCore;
using SheridanStudentPortal.Domain.Foundation.Course;
namespace Forum.Data;

public class ForumContext(DbContextOptions<ForumContext> options) : DbContext(options)
{
	public DbSet<Post> Posts => Set<Post>();
	public DbSet<Comment> Comments => Set<Comment>();
	public DbSet<GroupProject> Projects => Set<GroupProject>();
	public DbSet<Petition> Petitions => Set<Petition>();
	public DbSet<PetitionSignature> Signatures => Set<PetitionSignature>();
	public DbSet<Attachments> Attachments => Set<Attachments>();
	public DbSet<User> Users { get; set; }

	// Aybars Ay - Schedule Builder entities
	public DbSet<Course> ScheduleCourses => Set<Course>();
	public DbSet<CourseSection> ScheduleSections => Set<CourseSection>();
	public DbSet<TimeSlot> ScheduleTimeSlots => Set<TimeSlot>();
	public DbSet<Registration> ScheduleRegistrations => Set<Registration>();

	protected override void OnModelCreating(ModelBuilder b)
	{
		b.Entity<Post>().HasBaseType((Type?)null);
		b.Entity<Comment>().HasBaseType((Type?)null);
		b.Entity<GroupProject>().HasBaseType((Type?)null);
		b.Entity<Petition>().HasBaseType((Type?)null);
		b.Ignore<OwnedRecord>();
		b.Entity<Comment>().HasOne<Post>().WithMany().HasForeignKey(x => x.PostId);
		b.Entity<Attachments>().HasOne<Post>().WithMany().HasForeignKey(x => x.PostId);
		b.Entity<PetitionSignature>().Property(x => x.Student).HasMaxLength(100);
		b.Entity<PetitionSignature>().HasIndex(x => new { x.PetitionId, x.Student }).IsUnique();
		b.Entity<PetitionSignature>().HasOne<Petition>().WithMany().HasForeignKey(x => x.PetitionId);
		b.Entity<User>()
			.HasIndex(u => u.Username)
			.IsUnique();

		// Aybars Ay - Scheduling relationships and registration constraints
		b.Entity<Course>().ToTable("ScheduleCourses").HasKey(course => course.Id);
		b.Entity<CourseSection>().ToTable("ScheduleSections").HasKey(section => section.Id);
		b.Entity<TimeSlot>().ToTable("ScheduleTimeSlots").HasKey(slot => slot.Id);
		b.Entity<Registration>().ToTable("ScheduleRegistrations").HasKey(registration => registration.Id);

		b.Entity<Course>().HasMany(course => course.Sections).WithOne()
			.HasForeignKey(section => section.CourseId).OnDelete(DeleteBehavior.Restrict);
		b.Entity<CourseSection>().HasMany(section => section.TimeSlots).WithOne()
			.HasForeignKey(slot => slot.CourseSectionId).OnDelete(DeleteBehavior.Restrict);
		b.Entity<CourseSection>().HasIndex(section => new { section.CourseId, section.OptionNumber }).IsUnique();
		b.Entity<TimeSlot>().HasIndex(slot => slot.CourseSectionId);

		b.Entity<Registration>().HasOne<User>().WithMany()
			.HasForeignKey(registration => registration.UserId).OnDelete(DeleteBehavior.Restrict);
		b.Entity<Registration>().HasOne<Course>().WithMany()
			.HasForeignKey(registration => registration.CourseId).OnDelete(DeleteBehavior.Restrict);
		b.Entity<Registration>().HasOne(registration => registration.Section).WithMany()
			.HasForeignKey(registration => registration.CourseSectionId).OnDelete(DeleteBehavior.Restrict);
		b.Entity<Registration>().HasIndex(registration => new { registration.UserId, registration.CourseId }).IsUnique();
		b.Entity<Registration>().HasIndex(registration => registration.CourseId);
		b.Entity<Registration>().HasIndex(registration => registration.CourseSectionId);
	}
}