// Iaroslava Krysova 
using Forum.Data; using Forum.Models;
namespace Forum.Services;
public class PartnerMatchingService(ForumContext db) {
    public List<GroupProject> Search(string? q)=>db.Projects.Where(p=>q==null||p.Course.Contains(q)||p.Description.Contains(q)).OrderBy(p=>p.Closed).ToList();
    public bool Create(string author,string course,string description,string availability){if(!DiscussionService.Valid(course,description,availability))return false;db.Projects.Add(new GroupProject{Author=author,Course=course,Description=description,Availability=availability});db.SaveChanges();return true;}
    public bool Close(int id,string author){var p=db.Projects.Find(id);if(p==null||p.Author!=author)return false;p.Closed=true;db.SaveChanges();return true;}
}