namespace GamePortal.Models;

public class News
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime PublishedDate { get; set; } = DateTime.UtcNow;
    public int GameId { get; set; }
    public string ImageUrl { get; set; }

    // Navigation properties
    public Game Game { get; set; }
}
