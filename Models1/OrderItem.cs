using System.ComponentModel.DataAnnotations;

namespace App1.Models1;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    [Range(1, int.MaxValue, ErrorMessage = "Кількість має бути більше 0")]
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

