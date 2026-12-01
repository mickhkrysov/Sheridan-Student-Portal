// Principal author: Kharag Singh — Course information updates.
using Forum.Data;
using Forum.Models;

namespace Forum.Services;


// Handles course information updates.

public class CourseInformationService(ForumContext db)
{
    
    // Gets the information stored for a specific course.
    
    public CourseInformation? Search(string course)
    {
        return db.Set<CourseInformation>()
            .FirstOrDefault(c => c.Course == course);
    }

    
    // Creates or updates course information.
    
    public bool Save(
        int id,
        string course,
        string details,
        string staffMember)
    {
        if (string.IsNullOrWhiteSpace(course) ||
            string.IsNullOrWhiteSpace(details) ||
            string.IsNullOrWhiteSpace(staffMember))
        {
            return false;
        }

        var information = id == 0
            ? new CourseInformation()
            : db.Set<CourseInformation>().Find(id);

        if (information == null)
        {
            return false;
        }

        information.Course = course;
        information.Details = details;
        information.UpdatedBy = staffMember;
        information.Updated = DateTime.UtcNow;

        if (id == 0)
        {
            db.Set<CourseInformation>().Add(information);
        }

        db.SaveChanges();
        return true;
    }
}