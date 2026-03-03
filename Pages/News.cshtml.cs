using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePortal.Pages;

public class NewsModel : PageModel
{
    private readonly GamePortalContext _context;

    public List<News> NewsList { get; set; }

    public NewsModel(GamePortalContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        NewsList = _context.News
            .Include(n => n.Game)
            .OrderByDescending(n => n.PublishedDate)
            .ToList();
    }
}
