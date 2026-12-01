// Principal author: Kharag Singh — Course feedback analysis.
using Forum.Data;
using Forum.Models;

namespace Forum.Services;


// Creates summaries of student feedback for individual courses.

public class FeedbackSummaryService(ForumContext db)
{
    
    // Generates a summary of feedback submitted about a course.
    
    public FeedbackSummary Generate(string course)
    {
        var feedbackList = db.Set<Feedback>()
            .Where(f => f.Course == course)
            .ToList();

        return new FeedbackSummary
        {
            Course = course,

            // Counts the number of feedback submissions.
            FeedbackCount = feedbackList.Count,

            // Calculates the average rating when feedback exists.
            AverageRating = feedbackList.Count > 0
                ? feedbackList.Average(f => f.Rating)
                : 0,

            // Collects the concerns submitted by students.
            CommonConcerns = feedbackList
                .Where(f => !string.IsNullOrWhiteSpace(f.Concern))
                .Select(f => f.Concern)
                .Distinct()
                .ToList(),

            // Collects the improvement suggestions submitted by students.
            CommonSuggestions = feedbackList
                .Where(f => !string.IsNullOrWhiteSpace(f.Suggestion))
                .Select(f => f.Suggestion)
                .Distinct()
                .ToList()
        };
    }
}