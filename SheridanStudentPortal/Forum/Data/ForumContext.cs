// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
using Microsoft.EntityFrameworkCore;
using Forum.Models;
namespace Forum.Data;
/// <summary>Persists forum records.</summary>
public class ForumContext(DbContextOptions<ForumContext> options) : DbContext(options)
{
    /// <summary>Discussion posts.</summary>
    public DbSet<Post> Posts => Set<Post>();
    /// <summary>Post comments.</summary>
    public DbSet<Comment> Comments => Set<Comment>();
    /// <summary>Partner requests.</summary>
    public DbSet<GroupProject> Projects => Set<GroupProject>();
    /// <summary>Course petitions.</summary>
    public DbSet<Petition> Petitions => Set<Petition>();
    /// <summary>Petition signatures.</summary>
    public DbSet<PetitionSignature> Signatures => Set<PetitionSignature>();
    /// <summary>Uploaded attachments.</summary>
    public DbSet<Attachments> Attachments => Set<Attachments>();
    /// <summary>Defines relationships and unique signatures.</summary>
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
    }
}