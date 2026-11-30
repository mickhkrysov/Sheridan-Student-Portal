// Iaroslava Krysova
using Forum.Data; using Forum.Services; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization;
namespace Forum.Controllers;
[Authorize(Roles="Student,Staff")]
public class PetitionController(ForumContext db,PetitionService service):Controller{
    public IActionResult Index(){ViewBag.Counts=db.Signatures.GroupBy(s=>s.PetitionId).ToDictionary(g=>g.Key,g=>g.Count());return View(db.Petitions.ToList());}
    [Authorize(Roles="Student"),HttpPost,ValidateAntiForgeryToken] public IActionResult Save(int id,string course,string title,string content)=>service.Save(id,User.Identity!.Name!,course,title,content)?RedirectToAction(nameof(Index)):BadRequest();

    [Authorize(Roles="Student"),HttpPost,ValidateAntiForgeryToken] public IActionResult Sign(int id)=>service.Sign(id,User.Identity!.Name!)?RedirectToAction(nameof(Index)):BadRequest("Already signed or closed.");

    [Authorize(Roles="Student"),HttpPost,ValidateAntiForgeryToken] public IActionResult Close(int id)=>service.Close(id,User.Identity!.Name!)?RedirectToAction(nameof(Index)):Forbid();
}