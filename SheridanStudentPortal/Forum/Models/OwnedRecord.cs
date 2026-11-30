// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
namespace Forum.Models;
/// <summary>Abstract base for records owned by a student.</summary>
public abstract class OwnedRecord
{
    /// <summary>Gets or sets Author.</summary>
    public string Author { get; set; } = "";
    /// <summary>Gets or sets Created.</summary>
    public DateTime Created { get; set; } = DateTime.UtcNow;
    /// <summary>Gets or sets Id.</summary>
    public int Id { get; set; }
}