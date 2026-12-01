
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.Feedback;

[Authorize(Roles = "Student")]
public class IndexModel(FeedbackService service) : PageModel
{
    [BindProperty]
    public string Course { get; set; } = "";

    [BindProperty]
    public int Rating { get; set; }

    [BindProperty]
    public string Concern { get; set; } = "";

    [BindProperty]
    public string Suggestion { get; set; } = "";

    public void OnGet()
    {
    }

    public IActionResult OnPostSubmit()
    {
        string author = User.Identity!.Name!;

        bool saved = service.Save(
            0,
            author,
            Course,
            Rating,
            Concern,
            Suggestion
        );

        if (!saved)
        {
            ModelState.AddModelError(
                string.Empty,
                "Please enter valid feedback information."
            );

            return Page();
        }

        return RedirectToPage();
    }
}

