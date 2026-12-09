using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Database;
using WebApp.DataModels;
using WebApp.Platform;

namespace WebApp.Pages;

[Authorize]
public class AdminModel(AppDbContext db) : PageModel
{
    public List<Notification> Notifications { get; set; } = null!;

    [BindProperty]
    public CreateNotificationDto NewNotification { get; set; } = null!;

    [TempData]
    public Guid HighlightId { get; set; }

    public async Task OnGetAsync() => Notifications = await db.GetCurrentAndFutureNotificationsAsync();

    public async Task<IActionResult> OnPostAsync(CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            Notifications = await db.GetCurrentAndFutureNotificationsAsync();
            return Page();
        }

        var result = await db.AddNotification(NewNotification);
        if (result.Notification is null)
        {
            TempData.SetDisplayMessage(DisplayMessage.AlertContext.Danger,
                "There was an error adding the notification.");
            foreach (var err in result.Errors) ModelState.AddModelError(string.Empty, err);

            Notifications = await db.GetCurrentAndFutureNotificationsAsync();
            return Page();
        }

        HighlightId = result.Notification.Id;
        TempData.SetDisplayMessage(DisplayMessage.AlertContext.Success, "Notification successfully added.");
        return RedirectToPage("Admin", pageHandler: null, fragment: HighlightId.ToString());
    }

    public async Task<IActionResult> OnPostRemoveAsync(Guid? itemId, CancellationToken token)
    {
        if (itemId == null) return BadRequest();

        var result = await db.DeactivateNotification(itemId.Value);
        if (result.Notification is null)
        {
            TempData.SetDisplayMessage(DisplayMessage.AlertContext.Danger,
                "There was an error removing the notification.");
            foreach (var err in result.Errors) ModelState.AddModelError(string.Empty, err);

            Notifications = await db.GetCurrentAndFutureNotificationsAsync();
            return Page();
        }

        HighlightId = result.Notification.Id;
        TempData.SetDisplayMessage(DisplayMessage.AlertContext.Success, "Notification successfully removed.");
        return RedirectToPage("Admin");
    }
}
