// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
namespace Forum.Models;
/// <summary>Course petition.</summary>
public class Petition : OwnedRecord
{
    /// <summary>Gets or sets Course.</summary>
    public string Course { get; set; } = "";
    /// <summary>Gets or sets Title.</summary>
    public string Title { get; set; } = "";
    /// <summary>Gets or sets Content.</summary>
    public string Content { get; set; } = "";
    /// <summary>Gets or sets Closed.</summary>
    public bool Closed { get; set; }
}