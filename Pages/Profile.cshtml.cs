using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GamePortal.Data;

namespace GamePortal.Pages;

public class ProfileModel : PageModel
{
    private readonly GamePortalContext _context;

    public ProfileModel(GamePortalContext context)
    {
        _context = context;
    }

    public UserProfile Profile { get; set; }
    public int? CurrentUserId { get; set; }
    public string Message { get; set; }

    public IActionResult OnGet()
    {
        CurrentUserId = HttpContext.Session.GetInt32("UserId");
        
        if (CurrentUserId == null)
        {
            return RedirectToPage("/Auth/Login");
        }

        var user = _context.Users.FirstOrDefault(u => u.Id == CurrentUserId.Value);
        if (user == null)
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Auth/Login");
        }

        Profile = new UserProfile
        {
            Username = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            JoinDate = user.CreatedAt,
            OrderCount = user.Orders?.Count ?? 0,
            TotalSpent = user.Orders?.Sum(o => o.TotalPrice) ?? 0,
            Membership = user.Membership
        };

        return Page();
    }

    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Index");
    }

    public IActionResult OnPostChangePassword()
    {
        return RedirectToPage("/Auth/ChangePassword");
    }

    public IActionResult OnPostNotifications()
    {
        return RedirectToPage("/Account/Notifications");
    }

    public IActionResult OnPostPrivacy()
    {
        return RedirectToPage("/Account/Privacy");
    }
}

public class UserProfile
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public DateTime JoinDate { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public string Membership { get; set; }
}
