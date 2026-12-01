
using Forum.Models;
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.Feedback;

[Authorize(Roles = "Staff")]
public class SummaryModel(FeedbackService service) : PageModel
{
    public List<FeedbackSummary> Summaries { get; set; } = [];

    public void OnGet()
    {
        Summaries = service.GetSummaries();
    }
}
