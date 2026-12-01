// Iaroslava Krysova
// Stores user account information.

using System.ComponentModel.DataAnnotations;

namespace Forum.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = "Student";
}