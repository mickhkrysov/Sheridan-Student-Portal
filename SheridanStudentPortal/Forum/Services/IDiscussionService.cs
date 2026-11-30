// Iaroslava Krysova
using Forum.Models;
namespace Forum.Services;
public interface IDiscussionService {
    List<Post> Search(string? q);
    bool Save(int id, string author, string course, string title, string content);
    bool Delete(int id, string author);
}