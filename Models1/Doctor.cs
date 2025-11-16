namespace App1.Models1;

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
    
    public List<Appointment> Appointments { get; set; } = new();
}

