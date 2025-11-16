using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Teacher
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";
    
    public List<Course> Courses { get; set; } = new();
}

