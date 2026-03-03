using GamePortal.Data;
using GamePortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GamePortal.Pages.Auth;

public class LoginModel : PageModel
{
    private readonly GamePortalContext _context;

    public LoginModel(GamePortalContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Email { get; set; }

    [BindProperty]
    public string Password { get; set; }

    [BindProperty]
    public string Name { get; set; }

    [BindProperty]
    public string ConfirmPassword { get; set; }

    [BindProperty]
    public string Phone { get; set; }

    public string ErrorMessage { get; set; }
    public string SuccessMessage { get; set; }

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("UserId") != null)
        {
            return RedirectToPage("/Index");
        }
        return Page();
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
        {
            ErrorMessage = "Заполните email и пароль";
            return Page();
        }

        var user = _context.Users.FirstOrDefault(u => u.Email == Email);
        
        if (user == null)
        {
            ErrorMessage = "Неверен email или пароль";
            return Page();
        }

        if (!VerifyPassword(Password, user.PasswordHash))
        {
            ErrorMessage = "Неверен email или пароль";
            return Page();
        }

        SetSession(user);
        return RedirectToPage("/Profile");
    }

    public IActionResult OnPostRegister()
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

        var newUser = new User
        {
            Name = Name,
            Email = Email,
            Phone = Phone ?? "",
            PasswordHash = HashPassword(Password),
            CreatedAt = DateTime.UtcNow,
            Membership = "Bronze"
        };

        _context.Users.Add(newUser);
        _context.SaveChanges();

        SetSession(newUser);
        return RedirectToPage("/Profile");
    }

    private void SetSession(User user)
    {
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.Name);
        HttpContext.Session.SetString("UserEmail", user.Email);
        user.LastLoginAt = DateTime.UtcNow;
        _context.Users.Update(user);
        _context.SaveChanges();
    }

    private bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    private string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}
