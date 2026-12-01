
using Forum.Models;
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.Notes;

[Authorize(Roles = "Student")]
public class IndexModel(NoteService service) : PageModel
{
    public List<Note> Notes { get; set; } = [];

    [BindProperty]
    public int Id { get; set; }

    [BindProperty]
    public string Title { get; set; } = "";

    [BindProperty]
    public string Content { get; set; } = "";

    [BindProperty]
    public bool IsPublic { get; set; }

    [BindProperty]
    public DateTime? ExpirationDate { get; set; }

    [BindProperty]
    public int? LocationId { get; set; }

    public void OnGet()
    {
        string student = User.Identity!.Name!;
        Notes = service.Search(student);
    }

    public IActionResult OnPostSave()
    {
        string student = User.Identity!.Name!;

        bool saved = service.Save(
            Id,
            student,
            Title,
            Content,
            IsPublic,
            ExpirationDate,
            LocationId
        );

        if (!saved)
        {
            ModelState.AddModelError(
                string.Empty,
                "Please enter valid note information."
            );

            Notes = service.Search(student);
            return Page();
        }

        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        string student = User.Identity!.Name!;

        bool deleted = service.Delete(id, student);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToPage();
    }
}
