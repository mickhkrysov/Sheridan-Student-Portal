// Iaroslava Krysova
using Forum.Data; using Forum.Services; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization;
namespace Forum.Controllers;
[ApiController,Route("api/forum"),Authorize]
public class ForumApiController(ForumContext db,IDiscussionService service):ControllerBase{
    [HttpGet("posts"),Authorize(Roles="Student")] public IActionResult Posts(string? q)=>Ok(service.Search(q));
    [HttpGet("petitions"),Authorize(Roles="Student,Staff")] public IActionResult Petitions()=>Ok(db.Petitions.Select(p=>new{p.Id,p.Title,p.Course,p.Content,p.Closed,Support=db.Signatures.Count(s=>s.PetitionId==p.Id)}).ToList());
}