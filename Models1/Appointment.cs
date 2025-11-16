using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
    
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }
    public string Notes { get; set; } = "";
    
    public List<Prescription> Prescriptions { get; set; } = new();
}

