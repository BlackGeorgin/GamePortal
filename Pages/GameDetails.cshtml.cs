using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePortal.Pages;

public class GameDetailsModel : PageModel
{
    private readonly GamePortalContext _context;

    public Game Game { get; set; }
    public List<News> RelatedNews { get; set; }

    public GameDetailsModel(GamePortalContext context)
    {
        _context = context;
        Game = null;
        RelatedNews = new List<News>();
    }

    public IActionResult OnGet(int id)
    {
        Game = _context.Games
            .Include(g => g.Studio)
            .Include(g => g.News)
            .FirstOrDefault(g => g.Id == id);

        if (Game != null)
        {
            RelatedNews = Game.News
                .OrderByDescending(n => n.PublishedDate)
                .ToList();
        }
        else
        {
            RelatedNews = new List<News>();
        }

        return Page();
    }

    public IActionResult OnPostBuyGame(int id)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
        {
            return Redirect("/Auth/Login");
        }

        // Логика покупки игры
        TempData["SuccessMessage"] = "Игра успешно добавлена в библиотеку!";
        return RedirectToPage("/Profile");
    }

    public IActionResult OnPostAddToFavorites(int id)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
        {
            return Redirect("/Auth/Login");
        }

        // Логика добавления в избранное
        TempData["SuccessMessage"] = "Игра добавлена в избранное!";
        return RedirectToPage("/GameDetails", new { id });
    }
}
