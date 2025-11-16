namespace App1.Models1;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    
    public List<OrderItem> OrderItems { get; set; } = new();
}

