using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GamepadMapper.Core.Config;
using GamepadMapper.Core.Driver;
using GamepadMapper.Core.Input;
using GamepadMapper.Core.Mapping;
using GamepadMapper.Core.Output;
using System.Collections.ObjectModel;
using System.Windows;

namespace GamepadMapper.UI.ViewModels;

public sealed partial class MainViewModel : ObservableObject, IDisposable
{
    // ── 服务 ────────────────────────────────────────────────────
    private readonly ProfileRepository _repo  = new();
    private readonly HidHideHelper     _hidHide = new();
    private XInputProvider?            _input;
    private InterceptionOutput?        _interception;
    private MappingEngine?             _engine;

    // ── 驱动状态 ─────────────────────────────────────────────────
    [ObservableProperty] private bool   _interceptionReady;
    [ObservableProperty] private bool   _hidHideReady;
    [ObservableProperty] private bool   _controllerConnected;
    [ObservableProperty] private string _controllerName = "未检测到手柄";
    [ObservableProperty] private bool   _engineRunning;

    // ── 配置 ─────────────────────────────────────────────────────
    [ObservableProperty] private MappingProfile? _currentProfile;
    public ObservableCollection<string> ProfileNames { get; } = new();
    public MappingEditorViewModel Editor { get; } = new();

    // ── 手柄实时状态（用于 UI 可视化） ───────────────────────────
    [ObservableProperty] private bool _btnA, _btnB, _btnX, _btnY;
    [ObservableProperty] private bool _btnLb, _btnRb, _btnLt, _btnRt;
    [ObservableProperty] private bool _btnStart, _btnBack, _btnLs, _btnRs;
    [ObservableProperty] private bool _dpadUp, _dpadDown, _dpadLeft, _dpadRight;
    [ObservableProperty] private double _leftX, _leftY, _rightX, _rightY;
    [ObservableProperty] private double _ltValue, _rtValue;

    // ── 日志 ─────────────────────────────────────────────────────
    [ObservableProperty] private string _logText = "";

    public MainViewModel()
    {
        InitializeAsync();
    }

    private void InitializeAsync()
    {
        AppendLog("正在初始化...");

        // 初始化 Interception
        _interception = new InterceptionOutput();
        _interception.DiagLog += AppendLog;
        InterceptionReady = _interception.Initialize();
        AppendLog(InterceptionReady
            ? "✅ Interception 内核驱动就绪"
            : "⚠️  Interception 驱动未就绪 — 请以管理员身份运行 install-interception.exe /install 安装内核驱动，然后重启电脑");

        // 初始化 HidHide
        _hidHide.Initialize();
        HidHideReady = _hidHide.IsAvailable;
        if (HidHideReady)
        {
            _hidHide.WhitelistSelf();
            AppendLog("✅ HidHide 已就绪并加入白名单");
        }
        else
        {
            AppendLog("ℹ️  HidHide 未安装 — 可单独下载安装（github.com/nefarius/HidHide），安装后重启本软件即可自动启用");
        }

        // 加载配置文件列表
        RefreshProfiles();

        // 检测手柄
        DetectController();

        AppendLog("初始化完成");
    }

    private void DetectController()
    {
        var controllers = XInputProvider.EnumerateControllers().ToList();
        if (controllers.Count > 0)
        {
            var (idx, name) = controllers[0];
            _input = new XInputProvider(idx);
            ControllerConnected = true;
            ControllerName = name;
            AppendLog($"✅ 检测到手柄: {name}");
        }
        else
        {
            ControllerConnected = false;
            ControllerName = "未检测到手柄（请连接北通BT20）";
        }
    }

    // ── 引擎控制 ─────────────────────────────────────────────────

    [RelayCommand]
    public void StartEngine()
    {
        if (_engine != null || _input == null || _interception == null) return;
        if (CurrentProfile == null) LoadOrCreateDefaultProfile();

        if (HidHideReady)
        {
            _hidHide.AutoHideXInputControllers();
            AppendLog("🔒 手柄设备已通过 HidHide 隐藏");
        }

        _engine = new MappingEngine(_input, _interception, CurrentProfile!);
        _engine.StateUpdated += OnStateUpdated;
        _engine.LogMessage   += AppendLog;
        _engine.Start();

        EngineRunning = true;
        AppendLog("🚀 映射引擎已启动");
    }

    [RelayCommand]
    public void StopEngine()
    {
        if (_engine == null) return;
        _engine.StateUpdated -= OnStateUpdated;
        _engine.LogMessage   -= AppendLog;
        _engine.Stop();
        _engine = null;

        if (HidHideReady)
        {
            _hidHide.UnhideAll();
            AppendLog("🔓 手柄设备已恢复显示");
        }

        EngineRunning = false;
        AppendLog("⏹ 映射引擎已停止");
    }

    // ── 实时状态更新 ─────────────────────────────────────────────

    private void OnStateUpdated(Core.Input.ControllerState state)
    {
        Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            if (!state.IsConnected) return;
            BtnA    = state.IsPressed(ControllerButton.A);
            BtnB    = state.IsPressed(ControllerButton.B);
            BtnX    = state.IsPressed(ControllerButton.X);
            BtnY    = state.IsPressed(ControllerButton.Y);
            BtnLb   = state.IsPressed(ControllerButton.LeftBumper);
            BtnRb   = state.IsPressed(ControllerButton.RightBumper);
            BtnLt   = state.IsPressed(ControllerButton.LeftTrigger);
            BtnRt   = state.IsPressed(ControllerButton.RightTrigger);
            BtnStart= state.IsPressed(ControllerButton.Start);
            BtnBack = state.IsPressed(ControllerButton.Back);
            BtnLs   = state.IsPressed(ControllerButton.LeftThumb);
            BtnRs   = state.IsPressed(ControllerButton.RightThumb);
            DpadUp    = state.IsPressed(ControllerButton.DPadUp);
            DpadDown  = state.IsPressed(ControllerButton.DPadDown);
            DpadLeft  = state.IsPressed(ControllerButton.DPadLeft);
            DpadRight = state.IsPressed(ControllerButton.DPadRight);
            LeftX  = state.GetAxis(ControllerAxis.LeftThumbX);
            LeftY  = state.GetAxis(ControllerAxis.LeftThumbY);
            RightX = state.GetAxis(ControllerAxis.RightThumbX);
            RightY = state.GetAxis(ControllerAxis.RightThumbY);
            LtValue = state.GetAxis(ControllerAxis.LeftTrigger);
            RtValue = state.GetAxis(ControllerAxis.RightTrigger);
        });
    }

    // ── 配置管理 ─────────────────────────────────────────────────

    private void RefreshProfiles()
    {
        ProfileNames.Clear();
        foreach (var n in _repo.ListProfiles())
            ProfileNames.Add(n);
    }

    [RelayCommand]
    private void LoadOrCreateDefaultProfile()
    {
        var profile = _repo.Load("开放世界默认") ?? MappingProfile.CreateDefault();
        SetCurrentProfile(profile);
        _repo.Save(profile);
        RefreshProfiles();
    }

    [RelayCommand]
    private void SaveCurrentProfile()
    {
        if (CurrentProfile == null) return;
        // 先把编辑器里的修改写回配置对象
        Editor.ApplyAll();
        _engine?.UpdateProfile(CurrentProfile);
        _repo.Save(CurrentProfile);
        RefreshProfiles();
        AppendLog($"✅ 配置已保存: {CurrentProfile.Name}");
    }

    [RelayCommand]
    private void LoadProfile(string name)
    {
        var p = _repo.Load(name);
        if (p == null) return;
        SetCurrentProfile(p);
        _engine?.UpdateProfile(p);
        AppendLog($"📂 已加载配置: {name}");
    }

    [RelayCommand]
    private void NewProfile()
    {
        var name = $"自定义配置 {DateTime.Now:HHmmss}";
        var profile = MappingProfile.CreateDefault();
        profile.Name = name;
        _repo.Save(profile);
        SetCurrentProfile(profile);
        RefreshProfiles();
        AppendLog($"✨ 新建配置: {name}");
    }

    [RelayCommand]
    private void DeleteProfile(string name)
    {
        _repo.Delete(name);
        RefreshProfiles();
        AppendLog($"🗑 已删除配置: {name}");
        if (CurrentProfile?.Name == name)
            LoadOrCreateDefaultProfile();
    }

    [RelayCommand]
    private void RefreshControllers()
    {
        DetectController();
        AppendLog(ControllerConnected ? $"✅ 手柄已连接: {ControllerName}" : "❌ 未检测到手柄");
    }

    private void SetCurrentProfile(MappingProfile profile)
    {
        CurrentProfile = profile;
        Editor.LoadProfile(profile);
    }

    // ── 驱动安装引导 ─────────────────────────────────────────────

    [RelayCommand]
    private static void OpenInterceptionDownload()
        => DriverInstaller.OpenInterceptionDownload();

    [RelayCommand]
    private static void OpenHidHideDownload()
        => DriverInstaller.OpenHidHideDownload();

    // ── 日志 ─────────────────────────────────────────────────────

    private void AppendLog(string msg)
    {
        Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            LogText += msg + "\n";
            // 限制日志行数
            var lines = LogText.Split('\n');
            if (lines.Length > 100)
                LogText = string.Join("\n", lines[^80..]);
        });
    }

    public void Dispose()
    {
        StopEngine();
        _interception?.Dispose();
        _input?.Dispose();
    }
}
