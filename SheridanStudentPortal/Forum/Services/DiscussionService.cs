// Iaroslava Krysova
using Forum.Data;
using Forum.Models;
namespace Forum.Services;
public class DiscussionService(ForumContext db) : IDiscussionService {
 public List<Post> Search(string? q) => db.Posts.Where(p => q == null || p.Course.Contains(q) || p.Title.Contains(q) || p.Content.Contains(q)).OrderByDescending(p => p.Created).ToList();

 public static bool Valid(params string?[] values) => values.All(v => !string.IsNullOrWhiteSpace(v));
 public bool Save(int id, string author, string course, string title, string content) {
  if (!Valid(course,title,content)) return false;
  var p = id == 0 ? new Post { Author = author } : db.Posts.Find(id);
  if (p == null || p.Author != author) return false;
  p.Course=course; p.Title=title; p.Content=content;
  if(id==0) db.Posts.Add(p); db.SaveChanges(); return true;
 }
 public bool Delete(int id,string author) { var p=db.Posts.Find(id); if(p==null || p.Author!=author)return false; db.Posts.Remove(p); db.SaveChanges(); return true; }

 public bool SaveComment(int id,int postId,string author,string content) {
  if(!Valid(content)||db.Posts.Find(postId)==null)return false;
  var c=id==0?new Comment{Author=author,PostId=postId}:db.Comments.Find(id);
  if(c==null||c.Author!=author||c.PostId!=postId)return false;
  c.Content=content; if(id==0)db.Comments.Add(c);db.SaveChanges();return true;
 }
 public bool DeleteComment(int id,int postId,string author){var c=db.Comments.Find(id);if(c==null||c.Author!=author||c.PostId!=postId)return false;db.Comments.Remove(c);db.SaveChanges();return true;}
}