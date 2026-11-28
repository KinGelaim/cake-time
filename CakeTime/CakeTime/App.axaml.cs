using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace CakeTime;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new Views.MainWindow();
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactory)
        {
            singleViewFactory.MainViewFactory = () => new Views.MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
