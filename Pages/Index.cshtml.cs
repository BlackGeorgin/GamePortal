using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePortal.Pages;

public class IndexModel : PageModel
{
    private readonly GamePortalContext _context;

    public List<News> LatestNews { get; set; }
    public List<Game> FeaturedGames { get; set; }

    public IndexModel(GamePortalContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        LatestNews = _context.News
            .Include(n => n.Game)
            .OrderByDescending(n => n.PublishedDate)
            .Take(3)
            .ToList();

        FeaturedGames = _context.Games
            .Include(g => g.Studio)
            .Take(4)
            .ToList();
    }
}
