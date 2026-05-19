using GamepadMapper.Core.Input;
using GamepadMapper.Core.Output;

namespace GamepadMapper.Core.Mapping;

/// <summary>
/// 核心映射引擎 — 1ms 高频轮询手柄 → 执行键鼠注入
/// </summary>
public sealed class MappingEngine : IDisposable
{
    private readonly XInputProvider    _input;
    private readonly InterceptionOutput _output;
    private MappingProfile _profile;

    private Thread?   _pollThread;
    private volatile bool _running;
    private const int PollingIntervalMs = 1; // 1ms = ~1000Hz

    // 灵敏度缩放因子：将 UI 灵敏度值换算为每毫秒像素数
    // Sensitivity=20 → 20*0.05=1.0 px/ms → 满摇杆时约 1000px/sec
    private const double TickScale = 0.05;

    // 按键状态跟踪（避免重复发送 down/up）
    private readonly HashSet<ControllerButton> _prevPressed = new();

    // 左摇杆 WASD 模拟状态
    private bool _wDown, _aDown, _sDown, _dDown;

    // 摇杆鼠标累计（亚像素精度）
    private double _mouseAccX, _mouseAccY;

    // 诊断日志节流（每秒最多一条）
    private DateTime _lastAxisLog = DateTime.MinValue;

    public bool IsRunning => _running;
    public event Action<ControllerState>? StateUpdated;
    public event Action<string>?          LogMessage;

    public MappingEngine(
        XInputProvider     input,
        InterceptionOutput output,
        MappingProfile     profile)
    {
        _input   = input;
        _output  = output;
        _profile = profile;
    }

    public void UpdateProfile(MappingProfile profile)
    {
        _profile = profile;
        // 清理当前按键状态，避免卡键
        ReleaseAllKeys();
    }

    public void Start()
    {
        if (_running) return;
        _running = true;
        _pollThread = new Thread(PollLoop)
        {
            IsBackground = true,
            Priority     = ThreadPriority.Highest,
            Name         = "GamepadMapper.PollThread"
        };
        _pollThread.Start();
        Log("引擎已启动");
    }

    public void Stop()
    {
        _running = false;
        ReleaseAllKeys();
        Log("引擎已停止");
    }

    // ─────────────────── 主轮询循环 ─────────────────────────────

    private void PollLoop()
    {
        while (_running)
        {
            try
            {
                var state = _input.ReadState();
                StateUpdated?.Invoke(state);

                if (state.IsConnected)
                {
                    ProcessButtons(state);
                    ProcessAxes(state);
                    ProcessLeftStickWASD(state);
                }
                else
                {
                    ReleaseAllKeys();
                }
            }
            catch (Exception ex)
            {
                Log($"轮询异常: {ex.Message}");
            }

            Thread.Sleep(PollingIntervalMs);
        }
    }

    // ─────────────────── 按键处理 ────────────────────────────────

    private void ProcessButtons(ControllerState state)
    {
        foreach (var mapping in _profile.ButtonMappings)
        {
            bool isDown = state.IsPressed(mapping.Button);
            bool wasDown = _prevPressed.Contains(mapping.Button);

            switch (mapping.Activator)
            {
                case ActivatorType.SinglePress:
                    // 仅在按下边沿触发（wasDown=false → isDown=true）
                    if (isDown && !wasDown)
                        ExecuteMapping(mapping, true);
                    else if (!isDown && wasDown)
                        ExecuteMapping(mapping, false);
                    break;

                case ActivatorType.Hold:
                    if (isDown != wasDown)
                        ExecuteMapping(mapping, isDown);
                    break;

                case ActivatorType.Toggle:
                    if (isDown && !wasDown)
                    {
                        mapping.ToggleState = !mapping.ToggleState;
                        ExecuteMapping(mapping, mapping.ToggleState);
                    }
                    break;
            }

            if (isDown) _prevPressed.Add(mapping.Button);
            else        _prevPressed.Remove(mapping.Button);
        }
    }

    private void ExecuteMapping(ButtonMapping m, bool down)
    {
        switch (m.TargetType)
        {
            case MappingTargetType.Keyboard:
                _output.SendKey(m.KeyTarget, down);
                break;
            case MappingTargetType.MouseButton:
                _output.SendMouseButton(m.MouseTarget, down);
                break;
        }
    }

    // ─────────────────── 轴处理（右摇杆→鼠标） ──────────────────

    private void ProcessAxes(ControllerState state)
    {
        foreach (var mapping in _profile.AxisMappings)
        {
            if (mapping.TargetType != MappingTargetType.MouseMove) continue;

            double raw = state.GetAxis(mapping.Axis);
            double abs = Math.Abs(raw);

            // 死区处理
            if (abs < mapping.DeadZone)
            {
                raw = 0;
            }
            else
            {
                // 重新归一化（死区之外线性）
                raw = Math.Sign(raw) * (abs - mapping.DeadZone) / (1.0 - mapping.DeadZone);
            }

            if (raw == 0) continue;

            // 反转
            if (mapping.Invert) raw = -raw;

            // 指数曲线（小位移更精细）
            double curved = Math.Sign(raw) * Math.Pow(Math.Abs(raw), mapping.Exponent);

            // 累计亚像素
            double delta = curved * mapping.Sensitivity * TickScale;
            if (mapping.IsMouseX)
                _mouseAccX += delta;
            else
                _mouseAccY += delta;
        }

        // 取整并发送 — 使用 Truncate 保持方向一致
        int ix = (int)Math.Truncate(_mouseAccX);
        int iy = (int)Math.Truncate(_mouseAccY);

        if (ix != 0 || iy != 0)
        {
            _mouseAccX -= ix;
            _mouseAccY -= iy;
            _output.SendMouseMove(ix, iy);

            // 诊断日志：每秒最多打印一条，便于调试
            var now = DateTime.Now;
            if ((now - _lastAxisLog).TotalMilliseconds > 1000)
            {
                _lastAxisLog = now;
                Log($"🖱 鼠标移动: dx={ix}, dy={iy}  |  累计: accX={_mouseAccX:F2}, accY={_mouseAccY:F2}");
            }
        }
    }

    // ─────────────────── 左摇杆 → WASD ──────────────────────────

    private void ProcessLeftStickWASD(ControllerState state)
    {
        const double threshold = 0.35;

        double x = state.GetAxis(ControllerAxis.LeftThumbX);
        double y = state.GetAxis(ControllerAxis.LeftThumbY);

        bool w = y > threshold;
        bool s = y < -threshold;
        bool d = x > threshold;
        bool a = x < -threshold;

        SetKey(VKey.W, w, ref _wDown);
        SetKey(VKey.S, s, ref _sDown);
        SetKey(VKey.A, a, ref _aDown);
        SetKey(VKey.D, d, ref _dDown);
    }

    private void SetKey(VKey key, bool shouldDown, ref bool isDown)
    {
        if (shouldDown == isDown) return;
        _output.SendKey(key, shouldDown);
        isDown = shouldDown;
    }

    // ─────────────────── 清理 ────────────────────────────────────

    private void ReleaseAllKeys()
    {
        foreach (var btn in _prevPressed.ToList())
        {
            var mapping = _profile.ButtonMappings.FirstOrDefault(m => m.Button == btn);
            if (mapping != null) ExecuteMapping(mapping, false);
        }
        _prevPressed.Clear();

        SetKey(VKey.W, false, ref _wDown);
        SetKey(VKey.S, false, ref _sDown);
        SetKey(VKey.A, false, ref _aDown);
        SetKey(VKey.D, false, ref _dDown);
    }

    private void Log(string msg) => LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] {msg}");

    public void Dispose()
    {
        Stop();
        _input.Dispose();
        _output.Dispose();
    }
}
