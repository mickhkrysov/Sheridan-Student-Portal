
using Forum.Models;
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.Recommendations;

[Authorize]
public class IndexModel(CourseRecommendationService service) : PageModel
{
    [BindProperty]
    public string Course { get; set; } = "";

    [BindProperty]
    public string Title { get; set; } = "";

    [BindProperty]
    public string Description { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string SearchCourse { get; set; } = "";

    public List<CourseRecommendation> Recommendations { get; set; } = [];

    public void OnGet()
    {
        if (!string.IsNullOrWhiteSpace(SearchCourse))
        {
            Recommendations = service.Search(SearchCourse);
        }
    }

    public IActionResult OnPostSave()
    {
        string author = User.Identity!.Name!;

        bool saved = service.Save(
            author,
            Course,
            Title,
            Description
        );

        if (!saved)
        {
            ModelState.AddModelError(
                string.Empty,
                "Please enter valid recommendation information."
            );

            return Page();
        }

        return RedirectToPage();
    }
}

