using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePortal.Pages;

public class ShopModel : PageModel
{
    private readonly GamePortalContext _context;

    public List<Merchandise> Products { get; set; }
    public List<string> Categories { get; set; }

    public ShopModel(GamePortalContext context)
    {
        _context = context;
    }

    public void OnGet()
    {
        Products = _context.Merchandise
            .Include(m => m.Studio)
            .Where(m => m.StockQuantity > 0)
            .OrderBy(m => m.Name)
            .ToList();

        Categories = Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
    }

    public IActionResult OnPostAddToCart(int productId)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
        {
            return Redirect("/Auth/Login");
        }

        var product = _context.Merchandise.FirstOrDefault(m => m.Id == productId);
        if (product != null)
        {
            if (CartModel.AddToCart(_context, HttpContext, product.Id, "product", product.Price))
            {
                TempData["SuccessMessage"] = $"✅ \"{product.Name}\" добавлен в корзину!";
            }
            else
            {
                TempData["ErrorMessage"] = "Ошибка при добавлении в корзину";
            }
        }
        return RedirectToPage("/Cart");
    }
}
