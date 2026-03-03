using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GamePortal.Pages.Account;

public class NotificationsModel : PageModel
{
    [BindProperty]
    public bool EmailNotifications { get; set; } = true;

    [BindProperty]
    public bool OrderUpdates { get; set; } = true;

    [BindProperty]
    public bool NewsletterSubscribed { get; set; } = false;

    [BindProperty]
    public bool PromoEmails { get; set; } = true;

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
        SuccessMessage = "✅ Параметры уведомлений сохранены!";
        return Page();
    }
}
