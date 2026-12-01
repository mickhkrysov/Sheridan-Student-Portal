
using CourseInformationModel = Forum.Models.CourseInformation;
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.CourseInformation;

[Authorize]
public class IndexModel(CourseInformationService service) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    [BindProperty]
    public string Course { get; set; } = "";

    [BindProperty]
    public string Details { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string SearchCourse { get; set; } = "";

    public CourseInformationModel? Information { get; set; }

    public void OnGet()
    {
        if (!string.IsNullOrWhiteSpace(SearchCourse))
        {
            Information = service.Search(SearchCourse);
        }
    }

    public IActionResult OnPostSave()
    {
        string staffMember = User.Identity!.Name!;

        bool saved = service.Save(
            Id,
            Course,
            Details,
            staffMember
        );

        if (!saved)
        {
            ModelState.AddModelError(
                string.Empty,
                "Please enter valid course information."
            );

            return Page();
        }

        return RedirectToPage();
    }
}
