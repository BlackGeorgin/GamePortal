namespace GamePortal.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int MerchandiseId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    // Navigation properties
    public Order Order { get; set; }
    public Merchandise Merchandise { get; set; }
}
