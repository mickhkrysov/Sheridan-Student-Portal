// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
namespace Forum.Models;
/// <summary>Uploaded file associated with a post.</summary>
public class Attachments
{
    /// <summary>Gets or sets Id.</summary>
    public int Id { get; set; }
    /// <summary>Gets or sets PostId.</summary>
    public int PostId { get; set; }
    /// <summary>Gets or sets FileName.</summary>
    public string FileName { get; set; } = "";
    /// <summary>Gets or sets FileType.</summary>
    public string FileType { get; set; } = "";
    /// <summary>Gets or sets Data.</summary>
    public byte[] Data { get; set; } = [];
    /// <summary>Gets or sets UploadDate.</summary>
    public DateTime UploadDate { get; set; } = DateTime.UtcNow;
}