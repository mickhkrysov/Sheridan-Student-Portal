
using Forum.Models;
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.Notes;

/// <summary>
/// Handles the Notes page and its student actions.
/// </summary>
[Authorize(Roles = "Student")]
public class IndexModel(NoteService service) : PageModel
{
    /// <summary>
    /// Notes available to the signed-in student.
    /// </summary>
    public List<Note> Notes { get; set; } = [];

    /// <summary>
    /// List of Sheridan campus locations.
    /// </summary>
    public List<Location> Locations { get; set; } = [];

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

    /// <summary>
    /// Loads the notes and campus locations.
    /// </summary>
    public async Task OnGetAsync()
    {
        string student = User.Identity!.Name!;

        Notes = await service.GetVisibleNotes(student);
        Locations = await service.GetLocations();
    }

    /// <summary>
    /// Creates a note using the submitted form information.
    /// </summary>
    public async Task<IActionResult> OnPostSaveAsync()
    {
        string student = User.Identity!.Name!;

        var note = await service.Create(
            student,
            Title,
            Content,
            IsPublic,
            ExpirationDate,
            LocationId);

        if (note == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Please enter valid note information.");

            Notes = await service.GetVisibleNotes(student);
            Locations = await service.GetLocations();

            return Page();
        }

        return RedirectToPage();
    }

    /// <summary>
    /// Deletes a note belonging to the signed-in student.
    /// </summary>
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        string student = User.Identity!.Name!;

        bool deleted = await service.Delete(id, student);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToPage();
    }
}
