// Principal author: Kharag Singh — Course information updates.
namespace SheridanStudentPortal.Forum.Models
{
    // Stores updated information for a Sheridan course after staff review.
    public class CourseInformation
    {
        
        // Gets or sets the unique ID of the course information record.
        
        public int Id { get; set; }

        
        // Gets or sets the course associated with this information.
        
        public string Course { get; set; } = "";

        
        // Gets or sets the updated course information.
        
        public string Details { get; set; } = "";

        
        // Gets or sets the name of the staff member who made the update.
        
        public string UpdatedBy { get; set; } = "";

        
        // Gets or sets when the course information was last updated.
        
        public DateTime Updated { get; set; } = DateTime.UtcNow;
    }
}
