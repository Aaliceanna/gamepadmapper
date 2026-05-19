using System.Windows;
using GamepadMapper.UI.ViewModels;

namespace GamepadMapper.UI;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, ex) =>
        {
            MessageBox.Show($"未处理的异常:\n{ex.Exception.Message}",
                "GamepadMapper 错误", MessageBoxButton.OK, MessageBoxImage.Error);
            ex.Handled = true;
        };
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (MainWindow?.DataContext is MainViewModel vm)
            vm.StopEngine();
        base.OnExit(e);
    }
}
