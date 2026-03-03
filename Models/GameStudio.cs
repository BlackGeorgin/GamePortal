namespace GamePortal.Models;

public class GameStudio
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string WebsiteUrl { get; set; }
    public string LogoUrl { get; set; }
    public DateTime FoundedYear { get; set; }

    // Navigation properties
    public ICollection<Game> Games { get; set; } = new List<Game>();
    public ICollection<Merchandise> MerchandiseItems { get; set; } = new List<Merchandise>();
}
