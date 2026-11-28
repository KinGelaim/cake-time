using CakeTime.Domain;

namespace CakeTime.Application;

public sealed class NotificationService
{
    private readonly INotificationManagerService _notificationManagerService;
    private readonly IPermissionsService _permissionsService;

    public NotificationService(
        INotificationManagerService notificationManagerService,
        IPermissionsService permissionsService)
    {
        _notificationManagerService = notificationManagerService;
        _permissionsService = permissionsService;
    }

    public void RecalculateNotifications() =>
        Task.Run(() => _permissionsService.CheckAndRequestNotificationPermission())
            .ContinueWith(t =>
            {
                if (!t.IsCompletedSuccessfully)
                {
                    return;
                }

                _notificationManagerService.SendNotification("test title", "test body", DateTime.Now.AddSeconds(40));
            });
}