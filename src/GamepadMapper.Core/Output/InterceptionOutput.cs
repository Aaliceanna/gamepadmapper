using System.Runtime.InteropServices;
using static GamepadMapper.Core.Output.InterceptionNative;

namespace GamepadMapper.Core.Output;

/// <summary>
/// 内核级键鼠注入器（基于 Interception 驱动）
/// 注入路径与真实硬件完全相同，绕过用户层 hook
/// </summary>
public sealed class InterceptionOutput : IDisposable
{
    private IntPtr _ctx = IntPtr.Zero;
    private int    _keyboardDevice;
    private int    _mouseDevice;
    private bool   _ready;
    private bool   _disposed;

    public bool IsReady => _ready;

    /// <summary>诊断日志事件</summary>
    public event Action<string>? DiagLog;

    /// <summary>初始化 Interception 上下文，并找到键盘/鼠标设备句柄</summary>
    public bool Initialize()
    {
        // 先检查 interception.dll 是否存在
        var exeDir = AppContext.BaseDirectory;
        var dllPath = System.IO.Path.Combine(exeDir, "interception.dll");
        var dllInDrivers = System.IO.Path.Combine(exeDir, "drivers", "interception.dll");

        if (!System.IO.File.Exists(dllPath) && !System.IO.File.Exists(dllInDrivers))
        {
            DiagLog?.Invoke($"⚠️  interception.dll 未找到 (搜索路径: {exeDir})");
            return false;
        }

        DiagLog?.Invoke($"📁 interception.dll 位置: {(System.IO.File.Exists(dllPath) ? dllPath : dllInDrivers)}");

        try
        {
            _ctx = interception_create_context();
            if (_ctx == IntPtr.Zero)
            {
                DiagLog?.Invoke("❌ interception_create_context() 返回空 — 内核驱动未安装！");
                DiagLog?.Invoke("💡 解决方法: 以管理员身份运行 install-interception.exe /install 然后重启电脑");
                return false;
            }

            DiagLog?.Invoke("✅ Interception 上下文创建成功");

            // 设置最小过滤器，目的是让驱动枚举设备（不拦截用户输入）
            interception_set_filter(_ctx, interception_is_keyboard, FILTER_KEY_DOWN);
            interception_set_filter(_ctx, interception_is_mouse,    FILTER_MOUSE_NONE);

            // 枚举并找到第一个可用键盘设备
            _keyboardDevice = FindFirstDevice(1, 10, isKeyboard: true);
            _mouseDevice    = FindFirstDevice(11, 20, isKeyboard: false);

            DiagLog?.Invoke($"🎹 键盘设备: slot {_keyboardDevice}, 🖱 鼠标设备: slot {_mouseDevice}");

            // 找到后取消拦截，仅用于发送
            interception_set_filter(_ctx, interception_is_keyboard, FILTER_KEY_NONE);

            _ready = _keyboardDevice > 0 && _mouseDevice > 0;
            return _ready;
        }
        catch (DllNotFoundException ex)
        {
            DiagLog?.Invoke($"❌ 加载 interception.dll 失败: {ex.Message}");
            DiagLog?.Invoke("💡 请确保 interception.dll (x64) 在 exe 同目录下");
            return false;
        }
        catch (Exception ex)
        {
            DiagLog?.Invoke($"❌ Interception 初始化异常: {ex.Message}");
            return false;
        }
    }

    private int FindFirstDevice(int from, int to, bool isKeyboard)
    {
        // 方案1：先等待一个事件来激活设备
        int dev = interception_wait_with_timeout(_ctx, 500);
        if (dev > 0 && (isKeyboard ? interception_is_keyboard(dev) > 0
                                   : interception_is_mouse(dev) > 0))
            return dev;

        // 方案2：遍历已知设备槽位，通过 hardware_id 判断存在性
        for (int i = from; i <= to; i++)
        {
            var buf = Marshal.AllocHGlobal(512);
            int len = interception_get_hardware_id(_ctx, i, buf, 256);
            Marshal.FreeHGlobal(buf);
            if (len > 0) return i;
        }

        // 方案3：直接使用默认槽位（键盘=1，鼠标=11）
        return isKeyboard ? 1 : 11;
    }

    // ─────────────── 键盘注入 ──────────────────────────────────

    /// <summary>发送按键（按下+抬起）</summary>
    public void SendKey(VKey vkey, bool down)
    {
        if (!_ready || _keyboardDevice <= 0) return;
        if (!ScanCodeMap.TryGet(vkey, out var scan, out var ext)) return;

        // 清零 struct 防止 union 布局中残留垃圾数据
        var stroke = default(InterceptionStroke);
        stroke.Key.Code        = scan;
        stroke.Key.State       = (ushort)(ext
            ? (down ? 2 : 3)   // E0 按下=2, E0 抬起=3
            : (down ? 0 : 1)); // 按下=0, 抬起=1
        stroke.Key.Information = 0;

        interception_send(_ctx, _keyboardDevice, ref stroke, 1);
    }

    /// <summary>发送一次完整按键（按下+抬起）</summary>
    public void TapKey(VKey vkey)
    {
        SendKey(vkey, true);
        SendKey(vkey, false);
    }

    // ─────────────── 鼠标注入 ──────────────────────────────────

    /// <summary>发送鼠标相对移动</summary>
    public void SendMouseMove(int dx, int dy)
    {
        if (!_ready || _mouseDevice <= 0) return;

        var stroke = default(InterceptionStroke);
        stroke.Mouse.State = MOUSE_MOVE;
        stroke.Mouse.Flags = 0; // 相对移动
        stroke.Mouse.X     = dx;
        stroke.Mouse.Y     = dy;

        interception_send(_ctx, _mouseDevice, ref stroke, 1);
    }

    /// <summary>发送鼠标按键</summary>
    public void SendMouseButton(MouseButton btn, bool down)
    {
        if (!_ready || _mouseDevice <= 0) return;

        ushort state = (btn, down) switch
        {
            (MouseButton.Left,   true)  => MOUSE_LEFT_DOWN,
            (MouseButton.Left,   false) => MOUSE_LEFT_UP,
            (MouseButton.Right,  true)  => MOUSE_RIGHT_DOWN,
            (MouseButton.Right,  false) => MOUSE_RIGHT_UP,
            (MouseButton.Middle, true)  => MOUSE_MIDDLE_DOWN,
            (MouseButton.Middle, false) => MOUSE_MIDDLE_UP,
            _ => 0
        };

        if (state == 0) return;

        var stroke = default(InterceptionStroke);
        stroke.Mouse.State = state;
        stroke.Mouse.X     = 0;
        stroke.Mouse.Y     = 0;

        interception_send(_ctx, _mouseDevice, ref stroke, 1);
    }

    /// <summary>发送鼠标滚轮</summary>
    public void SendMouseWheel(int delta)
    {
        if (!_ready || _mouseDevice <= 0) return;

        var stroke = default(InterceptionStroke);
        stroke.Mouse.State   = 0x400; // INTERCEPTION_MOUSE_WHEEL
        stroke.Mouse.Rolling = (short)delta;

        interception_send(_ctx, _mouseDevice, ref stroke, 1);
    }

    public void Dispose()
    {
        if (!_disposed && _ctx != IntPtr.Zero)
        {
            interception_destroy_context(_ctx);
            _ctx = IntPtr.Zero;
        }
        _disposed = true;
    }
}

public enum MouseButton { Left, Right, Middle }
