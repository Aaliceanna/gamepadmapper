namespace GamepadMapper.Core.Output;

/// <summary>
/// 虚拟键代码 → PS/2 Set-1 扫描码映射表
/// Interception 驱动使用硬件扫描码，非 Windows 虚拟键码
/// </summary>
public static class ScanCodeMap
{
    // 扫描码 (code, isExtended)
    // isExtended=true 表示需要 E0 前缀（如方向键、右Ctrl等）
    private static readonly Dictionary<int, (ushort code, bool extended)> _map = new()
    {
        // ── 字母键 ──
        [(int)VKey.A] = (0x1E, false),
        [(int)VKey.B] = (0x30, false),
        [(int)VKey.C] = (0x2E, false),
        [(int)VKey.D] = (0x20, false),
        [(int)VKey.E] = (0x12, false),
        [(int)VKey.F] = (0x21, false),
        [(int)VKey.G] = (0x22, false),
        [(int)VKey.H] = (0x23, false),
        [(int)VKey.I] = (0x17, false),
        [(int)VKey.J] = (0x24, false),
        [(int)VKey.K] = (0x25, false),
        [(int)VKey.L] = (0x26, false),
        [(int)VKey.M] = (0x32, false),
        [(int)VKey.N] = (0x31, false),
        [(int)VKey.O] = (0x18, false),
        [(int)VKey.P] = (0x19, false),
        [(int)VKey.Q] = (0x10, false),
        [(int)VKey.R] = (0x13, false),
        [(int)VKey.S] = (0x1F, false),
        [(int)VKey.T] = (0x14, false),
        [(int)VKey.U] = (0x16, false),
        [(int)VKey.V] = (0x2F, false),
        [(int)VKey.W] = (0x11, false),
        [(int)VKey.X] = (0x2D, false),
        [(int)VKey.Y] = (0x15, false),
        [(int)VKey.Z] = (0x2C, false),

        // ── 数字键 ──
        [(int)VKey.D1] = (0x02, false),
        [(int)VKey.D2] = (0x03, false),
        [(int)VKey.D3] = (0x04, false),
        [(int)VKey.D4] = (0x05, false),
        [(int)VKey.D5] = (0x06, false),
        [(int)VKey.D6] = (0x07, false),
        [(int)VKey.D7] = (0x08, false),
        [(int)VKey.D8] = (0x09, false),
        [(int)VKey.D9] = (0x0A, false),
        [(int)VKey.D0] = (0x0B, false),

        // ── 功能键 ──
        [(int)VKey.F1]  = (0x3B, false),
        [(int)VKey.F2]  = (0x3C, false),
        [(int)VKey.F3]  = (0x3D, false),
        [(int)VKey.F4]  = (0x3E, false),
        [(int)VKey.F5]  = (0x3F, false),
        [(int)VKey.F6]  = (0x40, false),
        [(int)VKey.F7]  = (0x41, false),
        [(int)VKey.F8]  = (0x42, false),
        [(int)VKey.F9]  = (0x43, false),
        [(int)VKey.F10] = (0x44, false),
        [(int)VKey.F11] = (0x57, false),
        [(int)VKey.F12] = (0x58, false),

        // ── 特殊键 ──
        [(int)VKey.Space]     = (0x39, false),
        [(int)VKey.Return]    = (0x1C, false),
        [(int)VKey.Escape]    = (0x01, false),
        [(int)VKey.Back]      = (0x0E, false),
        [(int)VKey.Tab]       = (0x0F, false),
        [(int)VKey.Capital]   = (0x3A, false),
        [(int)VKey.LShift]    = (0x2A, false),
        [(int)VKey.RShift]    = (0x36, false),
        [(int)VKey.LControl]  = (0x1D, false),
        [(int)VKey.RControl]  = (0x1D, true),  // E0
        [(int)VKey.LAlt]      = (0x38, false),
        [(int)VKey.RAlt]      = (0x38, true),   // E0
        [(int)VKey.LWin]      = (0x5B, true),   // E0

        // ── 方向键（均为 E0 扩展键） ──
        [(int)VKey.Up]    = (0x48, true),
        [(int)VKey.Down]  = (0x50, true),
        [(int)VKey.Left]  = (0x4B, true),
        [(int)VKey.Right] = (0x4D, true),

        // ── 编辑键 ──
        [(int)VKey.Insert]   = (0x52, true),
        [(int)VKey.Delete]   = (0x53, true),
        [(int)VKey.Home]     = (0x47, true),
        [(int)VKey.End]      = (0x4F, true),
        [(int)VKey.PageUp]   = (0x49, true),
        [(int)VKey.PageDown] = (0x51, true),

        // ── 标点符号 ──
        [(int)VKey.OemMinus]   = (0x0C, false), // -
        [(int)VKey.OemPlus]    = (0x0D, false), // =
        [(int)VKey.OemOpenBrackets] = (0x1A, false), // [
        [(int)VKey.OemCloseBrackets] = (0x1B, false), // ]
        [(int)VKey.OemSemicolon] = (0x27, false), // ;
        [(int)VKey.OemQuotes]  = (0x28, false), // '
        [(int)VKey.OemComma]   = (0x33, false), // ,
        [(int)VKey.OemPeriod]  = (0x34, false), // .
        [(int)VKey.OemQuestion]= (0x35, false), // /
        [(int)VKey.OemBackslash]= (0x2B, false), // 

        // ── 小键盘 ──
        [(int)VKey.NumPad0] = (0x52, false),
        [(int)VKey.NumPad1] = (0x4F, false),
        [(int)VKey.NumPad2] = (0x50, false),
        [(int)VKey.NumPad3] = (0x51, false),
        [(int)VKey.NumPad4] = (0x4B, false),
        [(int)VKey.NumPad5] = (0x4C, false),
        [(int)VKey.NumPad6] = (0x4D, false),
        [(int)VKey.NumPad7] = (0x47, false),
        [(int)VKey.NumPad8] = (0x48, false),
        [(int)VKey.NumPad9] = (0x49, false),
        [(int)VKey.Multiply] = (0x37, false),
        [(int)VKey.Add]      = (0x4E, false),
        [(int)VKey.Subtract] = (0x4A, false),
        [(int)VKey.Decimal]  = (0x53, false),
        [(int)VKey.Divide]   = (0x35, true),  // E0
    };

    public static bool TryGet(VKey vkey, out ushort scanCode, out bool extended)
    {
        if (_map.TryGetValue((int)vkey, out var t))
        {
            scanCode = t.code;
            extended = t.extended;
            return true;
        }
        scanCode = 0;
        extended = false;
        return false;
    }
}

/// <summary>Windows 虚拟键码（精简版，仅列出常用键）</summary>
public enum VKey
{
    Back = 0x08, Tab = 0x09, Return = 0x0D, Escape = 0x1B, Space = 0x20,
    PageUp = 0x21, PageDown = 0x22, End = 0x23, Home = 0x24,
    Left = 0x25, Up = 0x26, Right = 0x27, Down = 0x28,
    Insert = 0x2D, Delete = 0x2E,
    D0 = 0x30, D1, D2, D3, D4, D5, D6, D7, D8, D9,
    A = 0x41, B, C, D, E, F, G, H, I, J, K, L, M,
    N, O, P, Q, R, S, T, U, V, W, X, Y, Z,
    LWin = 0x5B, RWin = 0x5C,
    NumPad0 = 0x60, NumPad1, NumPad2, NumPad3, NumPad4,
    NumPad5, NumPad6, NumPad7, NumPad8, NumPad9,
    Multiply = 0x6A, Add = 0x6B, Subtract = 0x6D, Decimal = 0x6E, Divide = 0x6F,
    F1 = 0x70, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12,
    Capital = 0x14,
    LShift = 0xA0, RShift = 0xA1,
    LControl = 0xA2, RControl = 0xA3,
    LAlt = 0xA4, RAlt = 0xA5,
    OemSemicolon = 0xBA, OemPlus = 0xBB, OemComma = 0xBC,
    OemMinus = 0xBD, OemPeriod = 0xBE, OemQuestion = 0xBF,
    OemOpenBrackets = 0xDB, OemBackslash = 0xDC, OemCloseBrackets = 0xDD,
    OemQuotes = 0xDE,
}
