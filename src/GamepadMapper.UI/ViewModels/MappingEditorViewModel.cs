using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GamepadMapper.Core.Input;
using GamepadMapper.Core.Mapping;
using GamepadMapper.Core.Output;
using System.Collections.ObjectModel;

namespace GamepadMapper.UI.ViewModels;

/// <summary>单条按键映射的可编辑包装</summary>
public sealed partial class ButtonMappingViewModel : ObservableObject
{
    private readonly ButtonMapping _source;

    [ObservableProperty] private Core.Input.ControllerButton _button;
    [ObservableProperty] private MappingTargetType _targetType;
    [ObservableProperty] private VKey               _keyTarget;
    [ObservableProperty] private MouseButton        _mouseTarget;
    [ObservableProperty] private ActivatorType      _activator;

    public ButtonMappingViewModel(ButtonMapping source)
    {
        _source      = source;
        _button      = source.Button;
        _targetType  = source.TargetType;
        _keyTarget   = source.KeyTarget;
        _mouseTarget = source.MouseTarget;
        _activator   = source.Activator;
    }

    /// <summary>将编辑结果写回原始模型</summary>
    public void Apply()
    {
        _source.TargetType  = TargetType;
        _source.KeyTarget   = KeyTarget;
        _source.MouseTarget = MouseTarget;
        _source.Activator   = Activator;
    }

    // 显示用
    public string ButtonLabel => Button.ToString();
    public bool IsKeyboard    => TargetType == MappingTargetType.Keyboard;
    public bool IsMouseButton => TargetType == MappingTargetType.MouseButton;

    partial void OnTargetTypeChanged(MappingTargetType value)
    {
        OnPropertyChanged(nameof(IsKeyboard));
        OnPropertyChanged(nameof(IsMouseButton));
    }
}

/// <summary>单条轴映射的可编辑包装</summary>
public sealed partial class AxisMappingViewModel : ObservableObject
{
    private readonly AxisMapping _source;

    [ObservableProperty] private Core.Input.ControllerAxis _axis;
    [ObservableProperty] private bool   _isMouseX;
    [ObservableProperty] private double _sensitivity;
    [ObservableProperty] private double _deadZone;
    [ObservableProperty] private bool   _invert;
    [ObservableProperty] private double _exponent;

    public AxisMappingViewModel(AxisMapping source)
    {
        _source      = source;
        _axis        = source.Axis;
        _isMouseX    = source.IsMouseX;
        _sensitivity = source.Sensitivity;
        _deadZone    = source.DeadZone;
        _invert      = source.Invert;
        _exponent    = source.Exponent;
    }

    public void Apply()
    {
        _source.IsMouseX    = IsMouseX;
        _source.Sensitivity = Sensitivity;
        _source.DeadZone    = DeadZone;
        _source.Invert      = Invert;
        _source.Exponent    = Exponent;
    }

    public string AxisLabel => Axis switch
    {
        Core.Input.ControllerAxis.RightThumbX => "右摇杆 X",
        Core.Input.ControllerAxis.RightThumbY => "右摇杆 Y",
        Core.Input.ControllerAxis.LeftThumbX  => "左摇杆 X",
        Core.Input.ControllerAxis.LeftThumbY  => "左摇杆 Y",
        Core.Input.ControllerAxis.LeftTrigger  => "左扳机",
        Core.Input.ControllerAxis.RightTrigger => "右扳机",
        _ => Axis.ToString()
    };
}

/// <summary>单条组合键映射的可编辑包装</summary>
public sealed partial class ComboMappingViewModel : ObservableObject
{
    private readonly ComboMapping _source;

    [ObservableProperty] private ControllerButton _button1;
    [ObservableProperty] private ControllerButton _button2;
    [ObservableProperty] private MappingTargetType _targetType;
    [ObservableProperty] private VKey              _keyTarget;
    [ObservableProperty] private MouseButton       _mouseTarget;
    [ObservableProperty] private ActivatorType     _activator;

    public ComboMappingViewModel(ComboMapping source)
    {
        _source      = source;
        _button1     = source.Button1;
        _button2     = source.Button2;
        _targetType  = source.TargetType;
        _keyTarget   = source.KeyTarget;
        _mouseTarget = source.MouseTarget;
        _activator   = source.Activator;
    }

    public void Apply()
    {
        _source.Button1     = Button1;
        _source.Button2     = Button2;
        _source.TargetType  = TargetType;
        _source.KeyTarget   = KeyTarget;
        _source.MouseTarget = MouseTarget;
        _source.Activator   = Activator;
    }

    public string ComboLabel => $"{Button1} + {Button2}";
    public bool IsKeyboard    => TargetType == MappingTargetType.Keyboard;
    public bool IsMouseButton => TargetType == MappingTargetType.MouseButton;

    partial void OnTargetTypeChanged(MappingTargetType value)
    {
        OnPropertyChanged(nameof(IsKeyboard));
        OnPropertyChanged(nameof(IsMouseButton));
    }
}

/// <summary>映射编辑器面板 ViewModel</summary>
public sealed partial class MappingEditorViewModel : ObservableObject
{
    private MappingProfile? _profile;

    public ObservableCollection<ButtonMappingViewModel> ButtonMappings { get; } = new();
    public ObservableCollection<AxisMappingViewModel>   AxisMappings   { get; } = new();
    public ObservableCollection<ComboMappingViewModel>  ComboMappings  { get; } = new();

    // 下拉选项列表
    public IEnumerable<VKey>                       AllKeys       { get; } = Enum.GetValues<VKey>();
    public IEnumerable<MouseButton>                AllMouseBtns  { get; } = Enum.GetValues<MouseButton>();
    public IEnumerable<MappingTargetType>          AllTargetTypes { get; } =
        new[] { MappingTargetType.Keyboard, MappingTargetType.MouseButton, MappingTargetType.Disabled };
    public IEnumerable<ActivatorType>              AllActivators { get; } = Enum.GetValues<ActivatorType>();

    [ObservableProperty] private ButtonMappingViewModel? _selectedMapping;
    [ObservableProperty] private AxisMappingViewModel?   _selectedAxis;
    [ObservableProperty] private ComboMappingViewModel?  _selectedCombo;

    // ── 组合键监听状态 ──────────────────────────────────────────
    [ObservableProperty] private bool   _isListeningCombo;
    [ObservableProperty] private string _comboListenStatus = "";

    private System.Windows.Threading.DispatcherTimer? _listenTimer;
    private XInputProvider? _listenInput;

    /// <summary>加载配置到编辑器</summary>
    public void LoadProfile(MappingProfile profile)
    {
        _profile = profile;
        ButtonMappings.Clear();
        AxisMappings.Clear();
        ComboMappings.Clear();

        foreach (var m in profile.ButtonMappings)
            ButtonMappings.Add(new ButtonMappingViewModel(m));

        foreach (var a in profile.AxisMappings)
            AxisMappings.Add(new AxisMappingViewModel(a));

        foreach (var c in profile.ComboMappings)
            ComboMappings.Add(new ComboMappingViewModel(c));
    }

    /// <summary>将所有编辑写回原始配置对象</summary>
    public void ApplyAll()
    {
        foreach (var vm in ButtonMappings) vm.Apply();
        foreach (var vm in AxisMappings)   vm.Apply();
        foreach (var vm in ComboMappings)  vm.Apply();
    }

    // ── 组合键操作 ──────────────────────────────────────────────

    /// <summary>开始监听手柄输入以捕获组合键</summary>
    [RelayCommand]
    private void StartListeningCombo()
    {
        if (IsListeningCombo) return;

        // 自动查找已连接的手柄（与主引擎相同逻辑）
        var controllers = XInputProvider.EnumerateControllers().ToList();
        if (controllers.Count == 0)
        {
            ComboListenStatus = "❌ 未检测到手柄，请先连接";
            return;
        }

        _listenInput = new XInputProvider(controllers[0].index);
        IsListeningCombo = true;
        ComboListenStatus = "🎮 请同时按下 2 个按键...";

        _listenTimer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16) // ~60Hz
        };
        _listenTimer.Tick += ListenTimerTick;
        _listenTimer.Start();
    }

    /// <summary>取消监听</summary>
    [RelayCommand]
    private void CancelListeningCombo()
    {
        StopListening();
        ComboListenStatus = "";
    }

    private void ListenTimerTick(object? sender, EventArgs e)
    {
        if (_listenInput == null) return;

        var state = _listenInput.ReadState();
        if (!state.IsConnected) return;

        // 收集当前按下的所有按键
        var pressed = new List<ControllerButton>();
        foreach (ControllerButton btn in Enum.GetValues<ControllerButton>())
        {
            if (state.IsPressed(btn))
                pressed.Add(btn);
        }

        if (pressed.Count == 1)
        {
            ComboListenStatus = $"🎮 已检测到 {pressed[0]}，再按一个...";
        }
        else if (pressed.Count >= 2)
        {
            // 捕获前 2 个按键
            var b1 = pressed[0];
            var b2 = pressed[1];

            // 检查是否已存在相同组合
            bool exists = ComboMappings.Any(c =>
                (c.Button1 == b1 && c.Button2 == b2) ||
                (c.Button1 == b2 && c.Button2 == b1));

            if (exists)
            {
                ComboListenStatus = $"⚠️ 组合 {b1}+{b2} 已存在！请按其他组合";
                return;
            }

            // 创建新组合映射
            var combo = new ComboMapping
            {
                Button1 = b1,
                Button2 = b2,
                TargetType = MappingTargetType.Keyboard,
                KeyTarget = VKey.D5,
                Activator = ActivatorType.SinglePress,
            };
            _profile?.ComboMappings.Add(combo);
            ComboMappings.Add(new ComboMappingViewModel(combo));

            ComboListenStatus = $"✅ 已添加组合: {b1} + {b2}";
            StopListening();
        }
    }

    private void StopListening()
    {
        _listenTimer?.Stop();
        _listenTimer = null;
        _listenInput?.Dispose();
        _listenInput = null;
        IsListeningCombo = false;
    }

    /// <summary>删除选中的组合映射</summary>
    [RelayCommand]
    private void RemoveCombo(ComboMappingViewModel? combo)
    {
        if (combo == null) return;
        ComboMappings.Remove(combo);
        // 同步删除配置模型中的数据
        _profile?.ComboMappings.RemoveAll(c =>
            c.Button1 == combo.Button1 && c.Button2 == combo.Button2);
    }

    // ── 右摇杆灵敏度快捷属性（直接绑定 Slider） ─────────────────

    public double RightStickSensitivity
    {
        get => AxisMappings.FirstOrDefault(a =>
            a.Axis == Core.Input.ControllerAxis.RightThumbX)?.Sensitivity ?? 15.0;
        set
        {
            foreach (var a in AxisMappings.Where(a =>
                a.Axis is Core.Input.ControllerAxis.RightThumbX
                       or Core.Input.ControllerAxis.RightThumbY))
            {
                a.Sensitivity = value;
            }
            OnPropertyChanged();
        }
    }

    public double RightStickDeadZone
    {
        get => AxisMappings.FirstOrDefault(a =>
            a.Axis == Core.Input.ControllerAxis.RightThumbX)?.DeadZone ?? 0.12;
        set
        {
            foreach (var a in AxisMappings.Where(a =>
                a.Axis is Core.Input.ControllerAxis.RightThumbX
                       or Core.Input.ControllerAxis.RightThumbY))
            {
                a.DeadZone = value;
            }
            OnPropertyChanged();
        }
    }

    // ── 右摇杆曲线指数快捷属性 ──────────────────────────────────
    public double RightStickExponent
    {
        get => AxisMappings.FirstOrDefault(a =>
            a.Axis == Core.Input.ControllerAxis.RightThumbX)?.Exponent ?? 2.0;
        set
        {
            foreach (var a in AxisMappings.Where(a =>
                a.Axis is Core.Input.ControllerAxis.RightThumbX
                       or Core.Input.ControllerAxis.RightThumbY))
            {
                a.Exponent = value;
            }
            OnPropertyChanged();
        }
    }
}
