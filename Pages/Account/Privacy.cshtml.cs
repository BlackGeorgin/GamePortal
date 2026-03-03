using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GamePortal.Pages.Account;

public class PrivacyModel : PageModel
{
    [BindProperty]
    public bool PublicProfile { get; set; } = false;

    [BindProperty]
    public bool ShowOrderHistory { get; set; } = false;

    [BindProperty]
    public bool AllowAnalytics { get; set; } = true;

    [BindProperty]
    public bool ShareGameActivity { get; set; } = false;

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

        // In a real app, save these settings to database
        SuccessMessage = "✅ Параметры приватности сохранены!";
        return Page();
    }

    public IActionResult OnPostDeleteAccount()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/Auth/Login");
        }

        // Here you would implement account deletion logic
        // For now, just clear session and redirect
        HttpContext.Session.Clear();
        return RedirectToPage("/Index");
    }
}
