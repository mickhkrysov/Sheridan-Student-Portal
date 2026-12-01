
// Principal author: Kharag Singh — Course feedback functionality.
using Forum.Data;
using Forum.Models;

namespace Forum.Services
{
    // Handles student course feedback operations.
    public class FeedbackService(ForumContext db)
    {
        // Gets feedback submitted about a specific course.

        public List<Feedback> Search(string course)
        {
            return db.Set<Feedback>()
                .Where(f => f.Course == course)
                .OrderByDescending(f => f.Created)
                .ToList();
        }

        // Creates or updates feedback submitted by a student.

        public bool Save(
            int id,
            string author,
            string course,
            int rating,
            string concern,
            string suggestion)
        {
            if (!DiscussionService.Valid(course, concern, suggestion))
            {
                return false;
            }

            if (rating < 1 || rating > 5)
            {
                return false;
            }

            var feedback = id == 0
                ? new Feedback { Author = author }
                : db.Set<Feedback>().Find(id);

            if (feedback == null || feedback.Author != author)
            {
                return false;
            }

            feedback.Course = course;
            feedback.Rating = rating;
            feedback.Concern = concern;
            feedback.Suggestion = suggestion;

            if (id == 0)
            {
                db.Set<Feedback>().Add(feedback);
            }

            db.SaveChanges();
            return true;
        }

        // Deletes feedback if the requesting student submitted it.

        public bool Delete(int id, string author)
        {
            var feedback = db.Set<Feedback>().Find(id);

            if (feedback == null || feedback.Author != author)
            {
                return false;
            }

            db.Set<Feedback>().Remove(feedback);
            db.SaveChanges();
            return true;
        }

        // Generates a summary of feedback for each course.

        public List<FeedbackSummary> GetSummaries()
        {
            var feedbackList = db.Set<Feedback>().ToList();

            return feedbackList
                .GroupBy(f => f.Course)
                .Select(group => new FeedbackSummary
                {
                    Course = group.Key,
                    FeedbackCount = group.Count(),

                    AverageRating = group.Average(f => f.Rating),

                    CommonConcerns = group
                        .Where(f => !string.IsNullOrWhiteSpace(f.Concern))
                        .GroupBy(
                            f => f.Concern.Trim(),
                            StringComparer.OrdinalIgnoreCase)
                        .OrderByDescending(g => g.Count())
                        .Take(5)
                        .Select(g => g.Key)
                        .ToList(),

                    CommonSuggestions = group
                        .Where(f => !string.IsNullOrWhiteSpace(f.Suggestion))
                        .GroupBy(
                            f => f.Suggestion.Trim(),
                            StringComparer.OrdinalIgnoreCase)
                        .OrderByDescending(g => g.Count())
                        .Take(5)
                        .Select(g => g.Key)
                        .ToList()
                })
                .OrderBy(summary => summary.Course)
                .ToList();
        }
    }
}
