// Iaroslava Krysova 
using Forum.Data; using Forum.Models;
namespace Forum.Services;
public class FileService(ForumContext db){
    public async Task<bool> Upload(int id,string author,IFormFile? file){if(file==null||file.Length==0||file.Length>5*1024*1024||db.Posts.Find(id)?.Author!=author)return false;var name=Path.GetFileName(file.FileName);if(!new[]{".pdf",".txt",".png",".jpg",".jpeg"}.Contains(Path.GetExtension(name).ToLowerInvariant()))return false;using var stream=new MemoryStream();await file.CopyToAsync(stream);db.Attachments.Add(new Attachments{PostId=id,FileName=name,FileType="application/octet-stream",Data=stream.ToArray()});await db.SaveChangesAsync();return true;}
}