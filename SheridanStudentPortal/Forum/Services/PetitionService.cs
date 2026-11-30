// Iaroslava Krysova
using Forum.Data; using Forum.Models; using Microsoft.EntityFrameworkCore;
namespace Forum.Services;
public class PetitionService(ForumContext db){
    public bool Save(int id,string author,string course,string title,string content){if(!DiscussionService.Valid(course,title,content))return false;var p=id==0?new Petition{Author=author}:db.Petitions.Find(id);if(p==null||p.Author!=author||p.Closed)return false;p.Course=course;p.Title=title;p.Content=content;if(id==0)db.Petitions.Add(p);db.SaveChanges();return true;}

    public bool Sign(int id,string student){var p=db.Petitions.Find(id);if(p==null||p.Closed||db.Signatures.Any(s=>s.PetitionId==id&&s.Student==student))return false;db.Signatures.Add(new PetitionSignature{PetitionId=id,Student=student});try{db.SaveChanges();return true;}catch(DbUpdateException){return false;}}
    public bool Close(int id,string author){var p=db.Petitions.Find(id);if(p==null||p.Author!=author)return false;p.Closed=true;db.SaveChanges();return true;}
}