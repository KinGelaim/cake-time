using Microsoft.Maui.ApplicationModel;

namespace CakeTime.Domain;

public interface IPermissionsService
{
    public Task<PermissionStatus> CheckAndRequestNotificationPermission();
}