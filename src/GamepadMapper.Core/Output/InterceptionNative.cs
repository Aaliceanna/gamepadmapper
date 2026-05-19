using System.Runtime.InteropServices;

namespace GamepadMapper.Core.Output;

/// <summary>
/// Interception 内核驱动 P/Invoke 声明
/// 驱动路径: interception.dll（需放在 exe 同目录）
/// 项目主页: https://github.com/oblitum/Interception
/// </summary>
internal static class InterceptionNative
{
    private const string DllName = "interception.dll";

    // ── 上下文生命周期 ──────────────────────────────────────────
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr interception_create_context();

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void interception_destroy_context(IntPtr context);

    // ── 过滤器设置 ──────────────────────────────────────────────
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void interception_set_filter(
        IntPtr context,
        InterceptionPredicate predicate,
        ushort filter);

    // ── 等待设备事件 ────────────────────────────────────────────
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int interception_wait(IntPtr context);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int interception_wait_with_timeout(
        IntPtr context, uint milliseconds);

    // ── 接收/发送事件 ───────────────────────────────────────────
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int interception_receive(
        IntPtr context, int device,
        ref InterceptionStroke stroke, uint nstroke);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int interception_send(
        IntPtr context, int device,
        ref InterceptionStroke stroke, uint nstroke);

    // ── 设备类型判断 ────────────────────────────────────────────
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int interception_is_keyboard(int device);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int interception_is_mouse(int device);

    // ── 硬件 ID 查询 ────────────────────────────────────────────
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int interception_get_hardware_id(
        IntPtr context, int device,
        IntPtr hardwareIdBuffer, uint capacity);

    // ── 代理（函数指针类型） ────────────────────────────────────
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int InterceptionPredicate(int device);

    // ── 键盘事件结构（8字节） ──────────────────────────────────
    [StructLayout(LayoutKind.Sequential)]
    public struct InterceptionKeyStroke
    {
        public ushort Code;        // PS/2 扫描码
        public ushort State;       // 0=按下 1=抬起 2=E0按下 3=E0抬起
        public uint   Information;
    }

    // ── 鼠标事件结构 ────────────────────────────────────────────
    // 必须与 MSVC 默认对齐匹配：rolling(short) 之后有 2 字节 padding
    // 才能让 x(int) 对齐到 4 字节边界
    //   offset 0: State (2)
    //   offset 2: Flags (2)
    //   offset 4: Rolling (2)
    //   offset 6: [padding 2]
    //   offset 8: X (4)
    //   offset 12: Y (4)
    //   = 16 字节
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public struct InterceptionMouseStroke
    {
        [FieldOffset(0)]  public ushort State;       // 按键状态位掩码
        [FieldOffset(2)]  public ushort Flags;       // INTERCEPTION_MOUSE_MOVE_ABSOLUTE=1
        [FieldOffset(4)]  public short  Rolling;     // 滚轮
        // offset 6-7: 2 字节 padding（匹配 MSVC 自然对齐）
        [FieldOffset(8)]  public int    X;           // 相对/绝对 X
        [FieldOffset(12)] public int    Y;           // 相对/绝对 Y
    }

    // ── Union 结构（sizeof(InterceptionMouseStroke) = 16） ────────
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public struct InterceptionStroke
    {
        [FieldOffset(0)] public InterceptionKeyStroke   Key;
        [FieldOffset(0)] public InterceptionMouseStroke Mouse;
    }

    // ── 鼠标状态位常量 ──────────────────────────────────────────
    public const ushort MOUSE_LEFT_DOWN   = 0x001;
    public const ushort MOUSE_LEFT_UP     = 0x002;
    public const ushort MOUSE_RIGHT_DOWN  = 0x004;
    public const ushort MOUSE_RIGHT_UP    = 0x008;
    public const ushort MOUSE_MIDDLE_DOWN = 0x010;
    public const ushort MOUSE_MIDDLE_UP   = 0x020;
    public const ushort MOUSE_MOVE        = 0x000; // 相对移动用 flags=0

    // ── 键盘过滤器常量 ──────────────────────────────────────────
    public const ushort FILTER_KEY_ALL  = 0xFFFF;
    public const ushort FILTER_KEY_DOWN = 0x01;
    public const ushort FILTER_KEY_NONE = 0x0000;

    // ── 鼠标过滤器常量 ──────────────────────────────────────────
    public const ushort FILTER_MOUSE_ALL  = 0xFFFF;
    public const ushort FILTER_MOUSE_NONE = 0x0000;
}
