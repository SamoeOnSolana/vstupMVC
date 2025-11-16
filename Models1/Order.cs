using System.Linq;

namespace App1.Models1;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "";
    
    public List<OrderItem> OrderItems { get; set; } = new();
    
    public decimal TotalAmount => OrderItems.Sum(item => item.UnitPrice * item.Quantity);
}
