using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePortal.Pages;

public class GamesModel : PageModel
{
    private readonly GamePortalContext _context;

    public List<Game> Games { get; set; } = new();
    public int GameId { get; set; }
    public GameDetailsModel Game { get; set; }

    public GamesModel(GamePortalContext context)
    {
        _context = context;
    }

    public void OnGet(int? id)
    {
        if (id.HasValue)
        {
            // Детали игры
            GameId = id.Value;
            var gameDetailsModel = new GameDetailsModel(_context);
            gameDetailsModel.OnGet(id.Value);
            Game = gameDetailsModel;
        }
        else
        {
            // Список всех игр
            Games = _context.Games
                .Include(g => g.Studio)
                .OrderBy(g => g.Title)
                .ToList();
        }
    }

    public IActionResult OnPostAddToCart(int gameId)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
        {
            return Redirect("/Auth/Login");
        }

        var game = _context.Games.FirstOrDefault(g => g.Id == gameId);
        if (game != null)
        {
            if (CartModel.AddToCart(_context, HttpContext, game.Id, "game", game.Price))
            {
                TempData["SuccessMessage"] = $"✅ \"{game.Title}\" добавлена в корзину!";
            }
            else
            {
                TempData["ErrorMessage"] = "Ошибка при добавлении в корзину";
            }
        }
        return RedirectToPage("/Cart");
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
        return RedirectToPage("/Games", new { id });
    }
}
