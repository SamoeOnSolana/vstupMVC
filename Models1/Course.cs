using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    
    [Range(1, 10, ErrorMessage = "Кредити від 1 до 10")]
    public int Credits { get; set; }
    
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    
    public List<Enrollment> Enrollments { get; set; } = new();
}

