using Android.Content;
using CakeTime.Platforms.Android.Services;

namespace CakeTime.Platforms.Android.Handlers;

[BroadcastReceiver(Enabled = true, Label = "Приемник широковещательной передачи локальных уведомлений")]
internal sealed class AlarmHandler : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if ((intent?.Extras) == null)
        {
            return;
        }

        var title = intent.GetStringExtra(NotificationManagerService.TitleKey);
        var message = intent.GetStringExtra(NotificationManagerService.MessageKey);

        var manager = NotificationManagerService.Instance ?? new NotificationManagerService();
        manager.Show(title, message);
    }
}