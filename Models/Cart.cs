namespace GamePortal.Models;

public class Cart
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public int? GameId { get; set; }
    public int? MerchandiseId { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Price { get; set; }

    // Navigation properties
    public Cart Cart { get; set; }
    public Game Game { get; set; }
    public Merchandise Merchandise { get; set; }
}
