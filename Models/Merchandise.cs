namespace GamePortal.Models;

public class Merchandise
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int StudioId { get; set; }
    public string ImageUrl { get; set; }
    public string Category { get; set; }
    public int StockQuantity { get; set; }

    // Navigation properties
    public GameStudio Studio { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
