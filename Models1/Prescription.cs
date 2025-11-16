using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Prescription
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;
    
    [Required(ErrorMessage = "Назва ліків обов'язкова")]
    public string MedicineName { get; set; } = "";
    
    [RegularExpression(@"^\d+mg \d+ рази на день$", ErrorMessage = "Формат: 100mg 2 рази на день")]
    public string Dosage { get; set; } = "";
}

