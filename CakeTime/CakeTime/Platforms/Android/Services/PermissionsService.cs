using CakeTime.Domain;
using ApplicationModel = Microsoft.Maui.ApplicationModel;

namespace CakeTime.Platforms.Android.Services;

internal sealed class PermissionsService : IPermissionsService
{
    public async Task<PermissionStatus> CheckAndRequestNotificationPermission()
    {
        var status = await ApplicationModel.Permissions.CheckStatusAsync<ApplicationModel.Permissions.PostNotifications>();

        if (status == PermissionStatus.Granted)
        {
            return status;
        }

        status = await MainThread.InvokeOnMainThreadAsync(
            ApplicationModel.Permissions.RequestAsync<ApplicationModel.Permissions.PostNotifications>);

        return status;
    }
}