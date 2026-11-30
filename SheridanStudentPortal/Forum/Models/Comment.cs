// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
namespace Forum.Models;
/// <summary>Comment on a discussion post.</summary>
public class Comment : OwnedRecord
{
    /// <summary>Gets or sets PostId.</summary>
    public int PostId { get; set; }
    /// <summary>Gets or sets Content.</summary>
    public string Content { get; set; } = "";
}