using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace GamepadMapper.UI;

/// <summary>
/// 纯 P/Invoke 实现的系统托盘图标，不依赖 WinForms
/// </summary>
public sealed class TrayIconHelper : IDisposable
{
    private const int WM_LBUTTONDBLCLK = 0x0203;
    private const int WM_RBUTTONUP     = 0x0205;
    private const int NIM_ADD          = 0x00000000;
    private const int NIM_MODIFY       = 0x00000001;
    private const int NIM_DELETE       = 0x00000002;
    private const int NIF_MESSAGE      = 0x00000001;
    private const int NIF_ICON         = 0x00000002;
    private const int NIF_TIP          = 0x00000004;
    private const int NIF_INFO         = 0x00000010;
    private const int NIIF_INFO        = 0x00000001;
    private const int WM_TRAYICON      = 0x8000 + 1;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NOTIFYICONDATA
    {
        public int    cbSize;
        public IntPtr hWnd;
        public int    uID;
        public int    uFlags;
        public int    uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szTip;
        public int    dwState, dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string szInfo;
        public int    uTimeout;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string szInfoTitle;
        public int    dwInfoFlags;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool Shell_NotifyIcon(int dwMessage, ref NOTIFYICONDATA lpdata);

    [DllImport("user32.dll")]
    private static extern IntPtr LoadIcon(IntPtr hInstance, IntPtr lpIconName);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    private NOTIFYICONDATA _nid;
    private HwndSource?    _hwndSource;
    private bool           _added;

    public event Action? DoubleClicked;
    public event Action? RightClicked;

    public void Initialize(Window owner, string tooltip)
    {
        var hwnd = new WindowInteropHelper(owner).Handle;

        _hwndSource = HwndSource.FromHwnd(hwnd);
        _hwndSource?.AddHook(WndProc);

        _nid = new NOTIFYICONDATA
        {
            cbSize          = Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd            = hwnd,
            uID             = 1,
            uFlags          = NIF_MESSAGE | NIF_ICON | NIF_TIP,
            uCallbackMessage= WM_TRAYICON,
            hIcon           = LoadIcon(IntPtr.Zero, (IntPtr)32512), // IDI_APPLICATION
            szTip           = tooltip,
        };
    }

    public void Show()
    {
        if (!_added)
        {
            Shell_NotifyIcon(NIM_ADD, ref _nid);
            _added = true;
        }
        else
        {
            Shell_NotifyIcon(NIM_MODIFY, ref _nid);
        }
    }

    public void Hide()
    {
        if (_added)
        {
            Shell_NotifyIcon(NIM_DELETE, ref _nid);
            _added = false;
        }
    }

    public void ShowBalloon(string title, string text)
    {
        _nid.uFlags     |= NIF_INFO;
        _nid.szInfoTitle = title;
        _nid.szInfo      = text;
        _nid.dwInfoFlags = NIIF_INFO;
        _nid.uTimeout    = 3000;
        Shell_NotifyIcon(NIM_MODIFY, ref _nid);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_TRAYICON)
        {
            int lp = lParam.ToInt32();
            if (lp == WM_LBUTTONDBLCLK) DoubleClicked?.Invoke();
            if (lp == WM_RBUTTONUP)     RightClicked?.Invoke();
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        Hide();
        _hwndSource?.RemoveHook(WndProc);
    }
}
