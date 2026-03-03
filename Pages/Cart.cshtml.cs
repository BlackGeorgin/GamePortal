using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;
using GamePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace GamePortal.Pages;

public class CartModel : PageModel
{
    private readonly GamePortalContext _context;

    public List<CartItem> Items { get; set; } = new();
    public decimal Total { get; set; }

    public CartModel(GamePortalContext context)
    {
        _context = context;
    }

    private Cart GetOrCreateUserCart(int userId)
    {
        var cart = _context.Carts.FirstOrDefault(c => c.UserId == userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            _context.Carts.Add(cart);
            _context.SaveChanges();
        }
        return cart;
    }

    private int? GetCurrentUserId()
    {
        var userEmail = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(userEmail))
            return null;

        var user = _context.Users.FirstOrDefault(u => u.Email == userEmail);
        return user?.Id;
    }

    public IActionResult OnGet()
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Redirect("/Auth/Login");
        }

        try
        {
            var cart = _context.Carts
                .Include(c => c.Items)
                .ThenInclude(ci => ci.Game)
                .Include(c => c.Items)
                .ThenInclude(ci => ci.Merchandise)
                .FirstOrDefault(c => c.UserId == userId.Value);

            Items = cart?.Items?.ToList() ?? new();
            Total = Items.Sum(item => item.Price * item.Quantity);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Ошибка при загрузке корзины";
            Items = new();
        }

        return Page();
    }

    public static bool AddToCart(GamePortalContext context, HttpContext httpContext, int itemId, string itemType, decimal price)
    {
        try
        {
            var userEmail = httpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return false;

            var user = context.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
                return false;

            var cart = context.Carts
                .Include(c => c.Items)
                .FirstOrDefault(c => c.UserId == user.Id);

            if (cart == null)
            {
                cart = new Cart { UserId = user.Id };
                context.Carts.Add(cart);
                context.SaveChanges();
            }

            var existingItem = cart.Items.FirstOrDefault(i => 
                (itemType == "game" && i.GameId == itemId && i.MerchandiseId == null) ||
                (itemType == "product" && i.MerchandiseId == itemId && i.GameId == null)
            );

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                context.CartItems.Add(new CartItem
                {
                    CartId = cart.Id,
                    Quantity = 1,
                    Price = price,
                    GameId = itemType == "game" ? itemId : null,
                    MerchandiseId = itemType == "product" ? itemId : null
                });
            }

            context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public IActionResult OnPostUpdateQuantity(int itemId, int quantity)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Redirect("/Auth/Login");
        }

        try
        {
            var normalizedQuantity = Math.Clamp(quantity, 1, 99);

            var item = _context.CartItems
                .Include(i => i.Cart)
                .ThenInclude(c => c.Items)
                .FirstOrDefault(i => i.Id == itemId && i.Cart.UserId == userId.Value);

            if (item != null)
            {
                item.Quantity = normalizedQuantity;
                _context.SaveChanges();

                // If AJAX request, return JSON
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    var cart = item.Cart;
                    var newTotal = cart.Items.Sum(i => i.Price * i.Quantity);
                    return new JsonResult(new 
                    { 
                        success = true, 
                        itemSubtotal = item.Price * item.Quantity,
                        cartTotal = newTotal
                    });
                }
            }
        }
        catch
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return new JsonResult(new { success = false, message = "Ошибка при обновлении" });
            }
            TempData["ErrorMessage"] = "Ошибка при обновлении количества";
        }

        return RedirectToPage();
    }

    public IActionResult OnPostRemoveItem(int itemId)
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Redirect("/Auth/Login");
        }

        try
        {
            var item = _context.CartItems
                .Include(i => i.Cart)
                .FirstOrDefault(i => i.Id == itemId && i.Cart.UserId == userId.Value);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }
        }
        catch
        {
            TempData["ErrorMessage"] = "Ошибка при удалении товара";
        }

        return RedirectToPage();
    }

    public IActionResult OnPostClearCart()
    {
        var userId = GetCurrentUserId();
        if (!userId.HasValue)
        {
            return Redirect("/Auth/Login");
        }

        try
        {
            var cartItems = _context.CartItems
                .Where(ci => ci.Cart.UserId == userId.Value)
                .ToList();
            
            if (cartItems.Any())
            {
                _context.CartItems.RemoveRange(cartItems);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Корзина очищена";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Ошибка при очистке корзины";
        }

        return RedirectToPage();
    }
}
