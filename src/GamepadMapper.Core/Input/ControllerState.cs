namespace GamepadMapper.Core.Input;

/// <summary>某一帧手柄状态快照</summary>
public sealed class ControllerState
{
    public bool IsConnected { get; init; }

    // 按键位掩码（XInput GamepadButtonFlags）
    public int Buttons { get; init; }

    // 摇杆原始值 -32768~32767
    public short LeftThumbX  { get; init; }
    public short LeftThumbY  { get; init; }
    public short RightThumbX { get; init; }
    public short RightThumbY { get; init; }

    // 扳机原始值 0~255
    public byte LeftTrigger  { get; init; }
    public byte RightTrigger { get; init; }

    /// <summary>判断指定按键是否按下</summary>
    public bool IsPressed(ControllerButton btn)
    {
        if (btn == ControllerButton.LeftTrigger)
            return LeftTrigger > 30;
        if (btn == ControllerButton.RightTrigger)
            return RightTrigger > 30;
        return (Buttons & (int)btn) != 0;
    }

    /// <summary>获取归一化轴值 -1.0~1.0</summary>
    public double GetAxis(ControllerAxis axis) => axis switch
    {
        ControllerAxis.LeftThumbX  => Normalize(LeftThumbX),
        ControllerAxis.LeftThumbY  => Normalize(LeftThumbY),
        ControllerAxis.RightThumbX => Normalize(RightThumbX),
        ControllerAxis.RightThumbY => Normalize(RightThumbY),
        ControllerAxis.LeftTrigger  => LeftTrigger / 255.0,
        ControllerAxis.RightTrigger => RightTrigger / 255.0,
        _ => 0
    };

    private static double Normalize(short v) =>
        v >= 0 ? v / 32767.0 : v / 32768.0;

    public static readonly ControllerState Disconnected =
        new() { IsConnected = false };
}
