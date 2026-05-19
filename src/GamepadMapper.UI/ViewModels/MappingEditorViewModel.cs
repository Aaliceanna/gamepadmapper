using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

/// <summary>映射编辑器面板 ViewModel</summary>
public sealed partial class MappingEditorViewModel : ObservableObject
{
    private MappingProfile? _profile;

    public ObservableCollection<ButtonMappingViewModel> ButtonMappings { get; } = new();
    public ObservableCollection<AxisMappingViewModel>   AxisMappings   { get; } = new();

    // 下拉选项列表
    public IEnumerable<VKey>                       AllKeys       { get; } = Enum.GetValues<VKey>();
    public IEnumerable<MouseButton>                AllMouseBtns  { get; } = Enum.GetValues<MouseButton>();
    public IEnumerable<MappingTargetType>          AllTargetTypes { get; } =
        new[] { MappingTargetType.Keyboard, MappingTargetType.MouseButton, MappingTargetType.Disabled };
    public IEnumerable<ActivatorType>              AllActivators { get; } = Enum.GetValues<ActivatorType>();

    [ObservableProperty] private ButtonMappingViewModel? _selectedMapping;
    [ObservableProperty] private AxisMappingViewModel?   _selectedAxis;

    /// <summary>加载配置到编辑器</summary>
    public void LoadProfile(MappingProfile profile)
    {
        _profile = profile;
        ButtonMappings.Clear();
        AxisMappings.Clear();

        foreach (var m in profile.ButtonMappings)
            ButtonMappings.Add(new ButtonMappingViewModel(m));

        foreach (var a in profile.AxisMappings)
            AxisMappings.Add(new AxisMappingViewModel(a));
    }

    /// <summary>将所有编辑写回原始配置对象</summary>
    public void ApplyAll()
    {
        foreach (var vm in ButtonMappings) vm.Apply();
        foreach (var vm in AxisMappings)   vm.Apply();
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
