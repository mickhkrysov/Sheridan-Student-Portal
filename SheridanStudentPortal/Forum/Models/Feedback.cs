// Principal author: Kharag Singh — Course feedback and data attribution.
namespace SheridanStudentPortal.Forum.Models
{
    // Stores feedback submitted by a student about a Sheridan course.
    // Inherits author, creation date, and ID from OwnedRecord.
    public class Feedback : OwnedRecord
    {
        
        // Gets or sets the course that the feedback is about.
        
        public string Course { get; set; } = "";

        
        // Gets or sets the student's rating for the course, from 1 to 5.
        
        public int Rating { get; set; }

        
        // Gets or sets the concern or issue reported by the student.
        
        public string Concern { get; set; } = "";

        
        // Gets or sets the student's suggestion for improving the course.
        
        public string Suggestion { get; set; } = "";
    }
}
