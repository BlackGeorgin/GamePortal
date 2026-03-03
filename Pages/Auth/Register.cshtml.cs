using GamePortal.Data;
using GamePortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GamePortal.Pages.Auth;

public class RegisterModel : PageModel
{
    private readonly GamePortalContext _context;

    public RegisterModel(GamePortalContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Name { get; set; }

    [BindProperty]
    public string Email { get; set; }

    [BindProperty]
    public string Phone { get; set; }

    [BindProperty]
    public string Password { get; set; }

    [BindProperty]
    public string ConfirmPassword { get; set; }

    public string ErrorMessage { get; set; }
    public string SuccessMessage { get; set; }

    public IActionResult OnPost()
    {
        if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Email) || 
            string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(ConfirmPassword))
        {
            ErrorMessage = "Заполните все обязательные поля";
            return Page();
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают";
            return Page();
        }

        if (Password.Length < 6)
        {
            ErrorMessage = "Пароль должен быть не менее 6 символов";
            return Page();
        }

        if (_context.Users.Any(u => u.Email == Email))
        {
            ErrorMessage = "Пользователь с таким email уже существует";
            return Page();
        }

        var user = new User
        {
            Name = Name,
            Email = Email,
            Phone = Phone ?? "",
            PasswordHash = HashPassword(Password),
            CreatedAt = DateTime.UtcNow,
            Membership = "Bronze"
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        // Auto login after registration
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.Name);
        HttpContext.Session.SetString("UserEmail", user.Email);

        return RedirectToPage("/Profile");
    }

    private string HashPassword(string password)
    {
        // Simple implementation - in production use BCrypt
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}
