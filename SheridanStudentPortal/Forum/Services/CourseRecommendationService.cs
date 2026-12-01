// Principal author: Kharag Singh — Course improvement recommendations.
using Forum.Data;
using Forum.Models;

namespace Forum.Services;

// Handles course improvement recommendations.

public class CourseRecommendationService(ForumContext db)
{
    
    // Gets all recommendations submitted for a specific course.
    
    public List<CourseRecommendation> Search(string course)
    {
        return db.Set<CourseRecommendation>()
            .Where(r => r.Course == course)
            .OrderByDescending(r => r.Created)
            .ToList();
    }

    
    // Creates a new course improvement recommendation.
    
    public bool Save(
        string author,
        string course,
        string title,
        string description)
    {
        if (string.IsNullOrWhiteSpace(course) ||
            string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(description))
        {
            return false;
        }

        var recommendation = new CourseRecommendation
        {
            Author = author,
            Course = course,
            Title = title,
            Description = description,
            Status = "Pending"
        };

        db.Set<CourseRecommendation>().Add(recommendation);
        db.SaveChanges();

        return true;
    }

    
    // Updates the review status of a recommendation.
    
    public bool UpdateStatus(int id, string status)
    {
        if (status != "Pending" &&
            status != "Approved" &&
            status != "Rejected")
        {
            return false;
        }

        var recommendation =
            db.Set<CourseRecommendation>().Find(id);

        if (recommendation == null)
        {
            return false;
        }

        recommendation.Status = status;
        db.SaveChanges();

        return true;
    }
}