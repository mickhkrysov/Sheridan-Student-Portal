// Principal author: Kharag Singh — Notes functionality and data attribution.
namespace SheridanStudentPortal.Forum.Models
{
    // Student-created note. A note can be private or public and may have an expiration date.
    public class Note : OwnedRecord
    {
        // Gets or sets the title of the note.
        public string Title { get; set; } = "";

        public string Author { get; set; } = "";
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public int Id { get; set; }
        // Gets or sets the main text/content of the note.

        public string Content { get; set; } = "";

        
        // Gets or sets whether the note is visible to other students.
       
        public bool IsPublic { get; set; }

        
        // Gets or sets when a public note stops being visible.
        //This can be null if no expiration date is specified.
        public DateTime? ExpirationDate { get; set; }

        // Gets or sets the ID of the campus associated with this note.
        public int? LocationId { get; set; }
        
        // Connects this note to its associated campus.
        public Location? Location { get; set; }
    }
}
