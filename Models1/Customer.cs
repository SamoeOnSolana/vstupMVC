using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    public string Email { get; set; } = "";
    
    [Required]
    [StringLength(15, MinimumLength = 10)]
    public string Phone { get; set; } = "";
    
    public List<Order> Orders { get; set; } = new();
}

