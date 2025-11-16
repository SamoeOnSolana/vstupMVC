using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public DateTime BirthDate { get; set; }
    
    [Required]
    [RegularExpression(@"^\d{3}-\d{3}-\d{3}$", ErrorMessage = "Формат: XXX-XXX-XXX")]
    public string InsuranceNumber { get; set; } = "";
    
    public List<Appointment> Appointments { get; set; } = new();
}

