using GamePortal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GamePortal.Pages.Auth;

public class ChangePasswordModel : PageModel
{
    private readonly GamePortalContext _context;

    public ChangePasswordModel(GamePortalContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string CurrentPassword { get; set; }

    [BindProperty]
    public string NewPassword { get; set; }

    [BindProperty]
    public string ConfirmPassword { get; set; }

    public string ErrorMessage { get; set; }
    public string SuccessMessage { get; set; }

    public IActionResult OnGet()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Auth/Login");
        }
        return Page();
    }

    public IActionResult OnPost()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Auth/Login");
        }

        if (string.IsNullOrEmpty(CurrentPassword) || string.IsNullOrEmpty(NewPassword) || 
            string.IsNullOrEmpty(ConfirmPassword))
        {
            ErrorMessage = "Заполните все поля";
            return Page();
        }

        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "Новые пароли не совпадают";
            return Page();
        }

        if (NewPassword.Length < 6)
        {
            ErrorMessage = "Новый пароль должен быть не менее 6 символов";
            return Page();
        }

        var user = _context.Users.FirstOrDefault(u => u.Id == userId.Value);
        if (user == null)
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Auth/Login");
        }

        // Verify current password
        if (!VerifyPassword(CurrentPassword, user.PasswordHash))
        {
            ErrorMessage = "Текущий пароль неверен";
            return Page();
        }

        // Update password
        user.PasswordHash = HashPassword(NewPassword);
        _context.Users.Update(user);
        _context.SaveChanges();

        SuccessMessage = "✅ Пароль успешно изменен!";
        return RedirectToPage("/Profile");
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
