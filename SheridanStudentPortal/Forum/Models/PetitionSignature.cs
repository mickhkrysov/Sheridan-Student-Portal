// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
namespace Forum.Models;
/// <summary>Unique student support for a petition.</summary>
public class PetitionSignature
{
    /// <summary>Gets or sets Id.</summary>
    public int Id { get; set; }
    /// <summary>Gets or sets PetitionId.</summary>
    public int PetitionId { get; set; }
    /// <summary>Gets or sets Student.</summary>
    public string Student { get; set; } = "";
}