using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    
    [Range(0, 100, ErrorMessage = "Оцінка від 0 до 100")]
    public int Grade { get; set; }
}

