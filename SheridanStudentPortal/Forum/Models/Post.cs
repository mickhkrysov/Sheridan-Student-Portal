// Iaroslava Krysova (Mik) 
namespace Forum.Models;
public class Post : OwnedRecord
{
    public string Title { get; set; } = "";
    public string Course { get; set; } = "";
    public string Content { get; set; } = "";
}