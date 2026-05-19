using SharpDX.XInput;

namespace GamepadMapper.Core.Input;

/// <summary>XInput 手柄读取器（支持北通BT20 XInput模式）</summary>
public sealed class XInputProvider : IDisposable
{
    private readonly Controller _controller;

    public int PlayerIndex { get; }

    public XInputProvider(int playerIndex = 0)
    {
        PlayerIndex = playerIndex;
        _controller = new Controller((UserIndex)playerIndex);
    }

    /// <summary>读取当前状态（每次调用返回最新快照）</summary>
    public ControllerState ReadState()
    {
        if (!_controller.IsConnected)
            return ControllerState.Disconnected;

        var state = _controller.GetState();
        var gp    = state.Gamepad;

        return new ControllerState
        {
            IsConnected  = true,
            Buttons      = (int)gp.Buttons,
            LeftThumbX   = gp.LeftThumbX,
            LeftThumbY   = gp.LeftThumbY,
            RightThumbX  = gp.RightThumbX,
            RightThumbY  = gp.RightThumbY,
            LeftTrigger  = gp.LeftTrigger,
            RightTrigger = gp.RightTrigger,
        };
    }

    /// <summary>枚举所有已连接的手柄（最多4个）</summary>
    public static IEnumerable<(int index, string name)> EnumerateControllers()
    {
        for (int i = 0; i < 4; i++)
        {
            var c = new Controller((UserIndex)i);
            if (c.IsConnected)
                yield return (i, $"XInput 手柄 #{i + 1}");
        }
    }

    public bool IsConnected => _controller.IsConnected;

    public void Dispose() { }
}
