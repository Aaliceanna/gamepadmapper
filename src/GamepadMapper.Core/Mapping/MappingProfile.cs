using GamepadMapper.Core.Output;
using System.Text.Json.Serialization;

namespace GamepadMapper.Core.Mapping;

// ── 映射目标类型 ────────────────────────────────────────────────
public enum MappingTargetType
{
    Keyboard,
    MouseButton,
    MouseMove,   // 仅轴映射
    Disabled,
}

// ── 激活方式 ────────────────────────────────────────────────────
public enum ActivatorType
{
    SinglePress,  // 单击（按下+抬起）
    Hold,         // 按住持续触发
    Toggle,       // 第一次按切换状态
}

// ── 单个按键映射规则 ─────────────────────────────────────────────
public sealed class ButtonMapping
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Input.ControllerButton Button { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MappingTargetType TargetType { get; set; } = MappingTargetType.Keyboard;

    // 键盘目标
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VKey KeyTarget { get; set; } = VKey.Space;

    // 鼠标按键目标
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MouseButton MouseTarget { get; set; } = MouseButton.Left;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActivatorType Activator { get; set; } = ActivatorType.Hold;

    // Toggle 状态（运行时，不序列化）
    [JsonIgnore] public bool ToggleState { get; set; }
}

// ── 轴（摇杆/扳机）映射规则 ─────────────────────────────────────
public sealed class AxisMapping
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Input.ControllerAxis Axis { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MappingTargetType TargetType { get; set; } = MappingTargetType.MouseMove;

    // 鼠标移动目标（X/Y 分量）
    public bool IsMouseX { get; set; } = true;  // true=控制X, false=控制Y

    // 灵敏度倍率（移动像素/帧）
    public double Sensitivity { get; set; } = 20.0;

    // 死区 (0.0~1.0)
    public double DeadZone { get; set; } = 0.12;

    // 是否反转
    public bool Invert { get; set; } = false;

    // 加速曲线指数（1.0=线性，2.0=平方加速）
    public double Exponent { get; set; } = 2.0;
}

// ── 组合键映射规则（2 键同按） ───────────────────────────────────
public sealed class ComboMapping
{
    // 组合键（恰好 2 个按键同时按下才触发）
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Input.ControllerButton Button1 { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Input.ControllerButton Button2 { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MappingTargetType TargetType { get; set; } = MappingTargetType.Keyboard;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VKey KeyTarget { get; set; } = VKey.D5;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MouseButton MouseTarget { get; set; } = MouseButton.Left;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ActivatorType Activator { get; set; } = ActivatorType.SinglePress;

    [JsonIgnore] public bool ToggleState { get; set; }

    /// <summary>显示标签，如 "DPadUp + DPadLeft"</summary>
    [JsonIgnore]
    public string Label => $"{Button1} + {Button2}";
}

// ── 完整配置文件 ──────────────────────────────────────────────────
public sealed class MappingProfile
{
    public string Name { get; set; } = "默认配置";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<ButtonMapping> ButtonMappings { get; set; } = new();
    public List<AxisMapping>   AxisMappings   { get; set; } = new();
    public List<ComboMapping>  ComboMappings  { get; set; } = new();

    /// <summary>创建适合开放世界游戏的默认配置（手柄→键鼠）</summary>
    public static MappingProfile CreateDefault()
    {
        return new MappingProfile
        {
            Name = "开放世界默认",
            ButtonMappings = new List<ButtonMapping>
            {
                new() { Button = Input.ControllerButton.A,           KeyTarget = VKey.Space,   Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.B,           KeyTarget = VKey.Escape,  Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.X,           KeyTarget = VKey.E,       Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.Y,           KeyTarget = VKey.R,       Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.LeftBumper,  KeyTarget = VKey.Q,       Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.RightBumper, KeyTarget = VKey.Tab,     Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.LeftTrigger, TargetType = MappingTargetType.MouseButton, MouseTarget = MouseButton.Right, Activator = ActivatorType.Hold },
                new() { Button = Input.ControllerButton.RightTrigger,TargetType = MappingTargetType.MouseButton, MouseTarget = MouseButton.Left,  Activator = ActivatorType.Hold },
                new() { Button = Input.ControllerButton.DPadUp,      KeyTarget = VKey.D1,      Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.DPadDown,    KeyTarget = VKey.D2,      Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.DPadLeft,    KeyTarget = VKey.D3,      Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.DPadRight,   KeyTarget = VKey.D4,      Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.Start,       KeyTarget = VKey.Return,  Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.Back,        KeyTarget = VKey.M,       Activator = ActivatorType.SinglePress, TargetType = MappingTargetType.Keyboard },
                new() { Button = Input.ControllerButton.LeftThumb,   KeyTarget = VKey.LShift,  Activator = ActivatorType.Hold,        TargetType = MappingTargetType.Keyboard },
            },
            AxisMappings = new List<AxisMapping>
            {
                // 左摇杆 → WASD 移动（通过按键模拟）
                // 右摇杆X → 鼠标X
                new() { Axis = Input.ControllerAxis.RightThumbX, TargetType = MappingTargetType.MouseMove, IsMouseX = true,  Sensitivity = 20.0, DeadZone = 0.12, Exponent = 2.0 },
                // 右摇杆Y → 鼠标Y
                new() { Axis = Input.ControllerAxis.RightThumbY, TargetType = MappingTargetType.MouseMove, IsMouseX = false, Sensitivity = 20.0, DeadZone = 0.12, Exponent = 2.0, Invert = true },
            }
        };
    }
}
