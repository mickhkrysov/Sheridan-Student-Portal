// Principal author: Kharag Singh — Course improvement recommendations.
namespace SheridanStudentPortal.Forum.Models
{
    // Stores suggested improvements to Sheridan courses
    // based on feedback submitted by students.
    public class CourseRecommendation : OwnedRecord
    {
     
        // Gets or sets the course associated with the recommendation.
      
        public string Course { get; set; } = "";

      
        // Gets or sets the title of the recommended improvement.
       
        public string Title { get; set; } = "";

        
        // Gets or sets the details explaining the suggested improvement.
       
        public string Description { get; set; } = "";

        
        // Gets or sets the review status of the recommendation.
        // A recommendation can be Pending, Approved, or Rejected.
      
        public string Status { get; set; } = "Pending";
    }
}
