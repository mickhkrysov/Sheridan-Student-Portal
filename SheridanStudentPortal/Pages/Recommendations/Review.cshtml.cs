
using Forum.Models;
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.Recommendations;

[Authorize(Roles = "Staff")]
public class ReviewModel(CourseRecommendationService service) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string SearchCourse { get; set; } = "";

    public List<CourseRecommendation> Recommendations { get; set; } = [];

    public void OnGet()
    {
        LoadRecommendations();
    }

    public IActionResult OnPostUpdateStatus(int id, string status)
    {
        bool updated = service.UpdateStatus(id, status);

        if (!updated)
        {
            ModelState.AddModelError(
                string.Empty,
                "The recommendation status could not be updated."
            );

            LoadRecommendations();
            return Page();
        }

        return RedirectToPage(new { SearchCourse });
    }

    private void LoadRecommendations()
    {
        if (!string.IsNullOrWhiteSpace(SearchCourse))
        {
            Recommendations = service.Search(SearchCourse);
        }
    }
}
