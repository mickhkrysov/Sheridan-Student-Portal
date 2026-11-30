// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
namespace Forum.Models;
/// <summary>Group partner request.</summary>
public class GroupProject : OwnedRecord
{
    /// <summary>Gets or sets Course.</summary>
    public string Course { get; set; } = "";
    /// <summary>Gets or sets Description.</summary>
    public string Description { get; set; } = "";
    /// <summary>Gets or sets Availability.</summary>
    public string Availability { get; set; } = "";
    /// <summary>Gets or sets Closed.</summary>
    public bool Closed { get; set; }
}