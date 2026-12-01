// Principal author: Kharag Singh — Notes functionality.
using Forum.Data;
using Forum.Models;
using SheridanStudentPortal.Forum.Models;
namespace SheridanStudentPortal.Forum.Services
{
    // Handles creating, viewing, updating, and deleting student notes.
    public class NoteService(ForumContext db)
    {
        
        // Gets notes created by a student and public notes shared by others.
        
        public List<Note> Search(string author)
        {
            return db.Set<Note>()
                .Where(n => n.Author == author || n.IsPublic)
                .OrderByDescending(n => n.Created)
                .ToList();
        }

        
        // Creates a new note or updates an existing note.
        // Only the student who created a note can update it.
        
        public bool Save(
            int id,
            string author,
            string title,
            string content,
            bool isPublic,
            DateTime? expirationDate,
            int? locationId)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(content))
            {
                return false;
            }

            var note = id == 0
                ? new Note { Author = author }
                : db.Set<Note>().Find(id);

            if (note == null || note.Author != author)
            {
                return false;
            }

            note.Title = title;
            note.Content = content;
            note.IsPublic = isPublic;
            note.ExpirationDate = expirationDate;
            note.LocationId = locationId;

            if (id == 0)
            {
                db.Set<Note>().Add(note);
            }

            db.SaveChanges();
            return true;
        }

        
        // Deletes a note if the requesting student created it.
        
        public bool Delete(int id, string author)
        {
            var note = db.Set<Note>().Find(id);

            if (note == null || note.Author != author)
            {
                return false;
            }

            db.Set<Note>().Remove(note);
            db.SaveChanges();
            return true;
        }
    }
}
