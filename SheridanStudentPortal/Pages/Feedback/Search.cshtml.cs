
using FeedbackModel = Forum.Models.Feedback;
using Forum.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Forum.Pages.Feedback;

[Authorize(Roles = "Staff")]
public class SearchModel(FeedbackService service) : PageModel
{
    public List<FeedbackModel> FeedbackList { get; set; } = [];

    public string Course { get; set; } = "";

    public void OnGet(string? course)
    {
        if (string.IsNullOrWhiteSpace(course))
        {
            return;
        }

        Course = course;
        FeedbackList = service.Search(course);
    }
}
