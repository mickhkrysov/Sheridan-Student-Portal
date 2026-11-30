// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
namespace Forum.Models;
/// <summary>Course discussion post.</summary>
public class Post : OwnedRecord
{
    /// <summary>Gets or sets Title.</summary>
    public string Title { get; set; } = "";
    /// <summary>Gets or sets Course.</summary>
    public string Course { get; set; } = "";
    /// <summary>Gets or sets Content.</summary>
    public string Content { get; set; } = "";
}