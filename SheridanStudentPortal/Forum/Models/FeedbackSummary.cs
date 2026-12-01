// Principal author: Kharag Singh — Course feedback and data attribution.
using Forum.Models;

namespace SheridanStudentPortal.Forum.Models
{
    // Organizes student feedback into a summary for a course.
    // Identifies common concerns and suggestions.
    public class FeedbackSummary 
    {
        
        // Gets or sets the course being summarized.
        
        public string Course { get; set; } = "";

        
        // Gets or sets the total number of feedback submissions.
        
        public int FeedbackCount { get; set; }

        
        // Gets or sets the average student rating for the course.
        
        public double AverageRating { get; set; }

        
        // Gets or sets the common concerns reported by students.
        
        public List<string> CommonConcerns { get; set; } = [];

        
        // Gets or sets the common suggestions submitted by students.
        
        public List<string> CommonSuggestions { get; set; } = [];
    }
}
