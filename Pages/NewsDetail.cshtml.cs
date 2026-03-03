using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePortal.Pages;

public class NewsDetailModel : PageModel
{
    private readonly GamePortalContext _context;

    public News NewsItem { get; set; }
    public List<News> RelatedNews { get; set; }

    public NewsDetailModel(GamePortalContext context)
    {
        _context = context;
        NewsItem = null;
        RelatedNews = new List<News>();
    }

    public void OnGet(int id)
    {
        System.Diagnostics.Debug.WriteLine($"NewsDetail OnGet called with id={id}");
        
        NewsItem = _context.News
            .Include(n => n.Game)
            .FirstOrDefault(n => n.Id == id);

        System.Diagnostics.Debug.WriteLine($"NewsItem found: {NewsItem?.Title ?? "NULL"}");

        if (NewsItem != null)
        {
            RelatedNews = _context.News
                .Where(n => n.GameId == NewsItem.GameId && n.Id != id)
                .OrderByDescending(n => n.PublishedDate)
                .Take(3)
                .ToList();
        }
        else
        {
            RelatedNews = new List<News>();
        }
    }
}
