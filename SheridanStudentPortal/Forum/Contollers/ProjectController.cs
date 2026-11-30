// Iaroslava Krysova
using Forum.Services; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authorization;
namespace Forum.Controllers;
[Authorize(Roles="Student")]
public class ProjectController(PartnerMatchingService service):Controller{
    public IActionResult Index(string? q)=>View(service.Search(q));
    [HttpPost,ValidateAntiForgeryToken] public IActionResult Create(string course,string description,string availability)=>service.Create(User.Identity!.Name!,course,description,availability)?RedirectToAction(nameof(Index)):BadRequest();

    [HttpPost,ValidateAntiForgeryToken] public IActionResult Close(int id)=>service.Close(id,User.Identity!.Name!)?RedirectToAction(nameof(Index)):Forbid();
}