// Principal author: Kharag Singh
namespace SheridanStudentPortal.Forum.Models
{
    //represents a sheridan college campus location
    //this location is associated with a student note
    public class Location
    {
        
        //Gets or sets the unique ID of the campus location.
        
        public int Id { get; set; }

        // Gets or sets the campus name (Trafalgar, Hazel, or Davis).
        public string Name { get; set; } = "";
    }
}
