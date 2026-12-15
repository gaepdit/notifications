using Microsoft.EntityFrameworkCore;
using WebApp.Database;
using WebApp.DataModels;

namespace WebApp.TestData;

public static class TestData
{
    public static async Task SeedDataAsync(AppDbContext context)
    {
        if (await context.Notifications.AnyAsync()) return;
        context.Notifications.AddRange(NotificationSeedItems);
        await context.SaveChangesAsync();
    }

    private static Guid CurrentNotificationId { get; } = IntToGuid(1);
    public static Guid InactiveNotificationId { get; } = IntToGuid(2);
    public static Guid ExpiredNotificationId { get; } = IntToGuid(3);
    private static Guid FutureNotificationId { get; } = IntToGuid(4);
    private static Guid FarFutureNotificationId { get; } = IntToGuid(5);
    private static Guid FutureInactiveNotificationId { get; } = IntToGuid(6);
    private static DateTime RightNow { get; } = DateTime.Now;

    public static List<Notification> NotificationSeedItems { get; } =
    [
        new(CurrentNotificationId)
        {
            Message = "Current notification",
            DisplayStart = RightNow.AddDays(-1).AddMinutes(-RightNow.Minute),
            DisplayEnd = RightNow.AddDays(1).AddHours(1).AddMinutes(30 - RightNow.Minute),
        },
        new(InactiveNotificationId)
        {
            Message = "Inactive notification",
            DisplayStart = RightNow.AddDays(-1).AddMinutes(-RightNow.Minute),
            DisplayEnd = RightNow.AddDays(1).AddHours(1).AddMinutes(-RightNow.Minute),
            Active = false,
        },
        new(ExpiredNotificationId)
        {
            Message = "Expired notification",
            DisplayStart = RightNow.AddDays(-2).AddMinutes(-RightNow.Minute),
            DisplayEnd = RightNow.AddDays(-1).AddHours(1).AddMinutes(30 - RightNow.Minute),
        },
        new(FutureNotificationId)
        {
            Message = "Future notification",
            DisplayStart = RightNow.AddDays(1).AddMinutes(-RightNow.Minute),
            DisplayEnd = RightNow.AddDays(1).AddHours(1).AddMinutes(-RightNow.Minute),
        },
        new(FarFutureNotificationId)
        {
            Message = "Far future notification",
            DisplayStart = RightNow.AddMonths(1).AddDays(1).AddMinutes(-RightNow.Minute),
            DisplayEnd = RightNow.AddMonths(2).AddDays(3).AddHours(4).AddMinutes(30 - RightNow.Minute),
        },
        new(FutureInactiveNotificationId)
        {
            Message = "Future inactive notification",
            DisplayStart = RightNow.AddDays(1).AddMinutes(-RightNow.Minute),
            DisplayEnd = RightNow.AddDays(2).AddHours(1).AddMinutes(-RightNow.Minute),
            Active = false,
        },
    ];

    private static Guid IntToGuid(int value)
    {
        var bytes = new byte[16];
        BitConverter.GetBytes(value).CopyTo(bytes, 0);
        return new Guid(bytes);
    }
}
