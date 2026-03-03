namespace GamePortal.Models;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Genre { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string PosterUrl { get; set; }
    public int StudioId { get; set; }

    // Navigation properties
    public GameStudio Studio { get; set; }
    public ICollection<News> News { get; set; } = new List<News>();
}
