using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using GamepadMapper.UI.ViewModels;

namespace GamepadMapper.UI;

public partial class MainWindow : Window
{
    private MainViewModel  Vm => (MainViewModel)DataContext;
    private TrayIconHelper _tray = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded  += OnLoaded;
        Closing += OnClosing;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _tray.Initialize(this, "GamepadMapper");
        _tray.DoubleClicked += ShowWindow;
        _tray.RightClicked  += OnTrayRightClick;
    }

    private void ProfileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox lb && lb.SelectedItem is string name)
            Vm.LoadProfileCommand.Execute(name);
    }

    // ── 关闭按钮 → 最小化到托盘 ──────────────────────────────────
    private void OnClosing(object? sender, CancelEventArgs e)
    {
        // 拦截关闭，改为隐藏到托盘
        e.Cancel = true;
        HideToTray();
    }

    private void HideToTray()
    {
        Hide();
        _tray.Show();
        _tray.ShowBalloon("GamepadMapper",
            Vm.EngineRunning ? "映射引擎运行中…" : "已最小化到托盘");
    }

    // ── 托盘交互 ─────────────────────────────────────────────────
    private void ShowWindow()
    {
        Dispatcher.Invoke(() =>
        {
            _tray.Hide();
            Show();
            WindowState = WindowState.Normal;
            Activate();
        });
    }

    private void OnTrayRightClick()
    {
        Dispatcher.Invoke(() =>
        {
            var menu = new ContextMenu();

            var showItem = new MenuItem { Header = "显示主窗口" };
            showItem.Click += (_, _) => ShowWindow();
            menu.Items.Add(showItem);

            menu.Items.Add(new Separator());

            var exitItem = new MenuItem { Header = "退出" };
            exitItem.Click += (_, _) => RealExit();
            menu.Items.Add(exitItem);

            menu.IsOpen = true;
        });
    }

    private void RealExit()
    {
        _tray.Dispose();
        Vm.Dispose();
        // 允许窗口真正关闭
        Closing -= OnClosing;
        Application.Current.Shutdown();
    }
}
