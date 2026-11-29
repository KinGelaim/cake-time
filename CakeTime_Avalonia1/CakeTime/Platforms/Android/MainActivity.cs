#if __ANDROID__
using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace CakeTime;

[Activity(
    Label = "CakeTime",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}
#endif
