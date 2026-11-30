// Principal author: Iaroslava Krysova (Mik) — proposed contribution; review before submission.
using Forum.Data; using Forum.Services; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization;
namespace Forum.Controllers;
/// <summary>Handles student discussions and moderation of owned posts.</summary>
[Authorize(Roles="Student")]
public class PostController(ForumContext db, IDiscussionService service, DiscussionService comments, FileService files):Controller {
 /// <summary>Displays searchable posts.</summary>
 public IActionResult Index(string? q)=>View(service.Search(q));
 /// <summary>Displays a post and its comments.</summary>
 public IActionResult Details(int id){var p=db.Posts.Find(id);if(p==null)return NotFound();ViewBag.Comments=db.Comments.Where(c=>c.PostId==id).ToList();ViewBag.Files=db.Attachments.Where(a=>a.PostId==id).Select(a=>new Forum.Models.Attachments{Id=a.Id,FileName=a.FileName}).ToList();return View(p);}
 /// <summary>Saves a post.</summary>
 [HttpPost,ValidateAntiForgeryToken] public IActionResult Save(int id,string course,string title,string content)=>service.Save(id,User.Identity!.Name!,course,title,content)?RedirectToAction(nameof(Index)):BadRequest("Invalid post or owner.");
 /// <summary>Deletes a post.</summary>
 [HttpPost,ValidateAntiForgeryToken] public IActionResult Delete(int id)=>service.Delete(id,User.Identity!.Name!)?RedirectToAction(nameof(Index)):Forbid();
 /// <summary>Saves a comment.</summary>
 [HttpPost,ValidateAntiForgeryToken] public IActionResult Comment(int id,int postId,string content)=>comments.SaveComment(id,postId,User.Identity!.Name!,content)?RedirectToAction(nameof(Details),new{id=postId}):BadRequest();
 /// <summary>Deletes a comment.</summary>
 [HttpPost,ValidateAntiForgeryToken] public IActionResult DeleteComment(int id,int postId)=>comments.DeleteComment(id,postId,User.Identity!.Name!)?RedirectToAction(nameof(Details),new{id=postId}):Forbid();
 /// <summary>Uploads a file.</summary>
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Upload(int id,IFormFile file)=>await files.Upload(id,User.Identity!.Name!,file)?RedirectToAction(nameof(Details),new{id}):BadRequest("Invalid attachment.");
 /// <summary>Downloads a file without rendering active content.</summary>
 public IActionResult Download(int id){var a=db.Attachments.Find(id);return a==null?NotFound():File(a.Data,a.FileType,a.FileName);}
}