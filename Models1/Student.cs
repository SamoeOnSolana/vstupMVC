using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";
    public DateTime BirthDate { get; set; }
    
    public List<Enrollment> Enrollments { get; set; } = new();
}

