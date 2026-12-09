using Microsoft.EntityFrameworkCore;
using WebApp.Database;

namespace WebApp.DataModels;

public static class Repository
{
    extension(AppDbContext db)
    {
        // Read

        public async Task<bool> DbAvailable() => await db.Database.CanConnectAsync();

        public async Task<List<Notification>> GetCurrentNotificationsAsync() =>
            await db.Notifications
                .Where(n => n.Active && n.DisplayStart < DateTime.Now && DateTime.Now < n.DisplayEnd)
                .OrderBy(n => n.DisplayStart).ThenBy(n => n.DisplayEnd).ToListAsync();

        public async Task<List<Notification>> GetCurrentAndFutureNotificationsAsync() =>
            await db.Notifications
                .Where(n => n.Active && DateTime.Now < n.DisplayEnd)
                .OrderBy(n => n.DisplayStart).ThenBy(n => n.DisplayEnd).ToListAsync();

        // Write

        public async Task<(Notification? Notification, List<string> Errors)> AddNotification(
            CreateNotificationDto resource)
        {
            var validator = new CreateNotificationValidator();
            var validationResult = await validator.ValidateAsync(resource);
            if (!validationResult.IsValid)
                return (null, validationResult.Errors.Select(e => e.ErrorMessage).ToList());

            var notification = Notification.Create(resource);
            await db.Notifications.AddAsync(notification);
            await db.SaveChangesAsync();
            return (notification, []);
        }

        public Task<(Notification? Notification, List<string> Errors)> DeactivateNotification(
            DeactivateNotificationDto resource) => db.DeactivateNotification(resource.Id);

        public async Task<(Notification? Notification, List<string> Errors)> DeactivateNotification(Guid id)
        {
            var notification = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id);
            if (notification == null) return (null, ["Notification ID not found."]);

            var validator = new DeactivateNotificationValidator();
            var validationResult = await validator.ValidateAsync(notification);
            if (!validationResult.IsValid)
                return (null, validationResult.Errors.Select(e => e.ErrorMessage).ToList());

            notification.Deactivate();
            await db.SaveChangesAsync();
            return (notification, []);
        }
    }
}
