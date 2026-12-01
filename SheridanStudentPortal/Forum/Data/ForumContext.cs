//Iaroslava Krysova
using Microsoft.EntityFrameworkCore;
using Forum.Models;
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
    }
}