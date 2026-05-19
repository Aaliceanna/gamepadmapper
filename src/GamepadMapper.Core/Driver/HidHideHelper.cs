using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Management;
using Microsoft.Win32.SafeHandles;

namespace GamepadMapper.Core.Driver;

/// <summary>
/// HidHide 集成助手 — 直接通过 DeviceIoControl 与驱动通信
/// 无需第三方 NuGet 包，完全自包含
/// HidHide 下载: https://github.com/nefarius/HidHide/releases
/// </summary>
public sealed class HidHideHelper : IDisposable
{
    // HidHide 控制设备路径
    private const string DevicePath = @"\\.\HidHide";

    // IOCTL 控制码
    private const uint IOCTL_GET_WHITELIST = 0x80016000;
    private const uint IOCTL_SET_WHITELIST = 0x80016004;
    private const uint IOCTL_GET_BLACKLIST = 0x80016008;
    private const uint IOCTL_SET_BLACKLIST = 0x8001600C;
    private const uint IOCTL_GET_ACTIVE    = 0x80016010;
    private const uint IOCTL_SET_ACTIVE    = 0x80016014;

    private SafeFileHandle? _device;
    public  bool IsAvailable { get; private set; }

    private readonly List<string> _hiddenThisSession = new();

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateFile(
        string lpFileName, uint dwDesiredAccess, uint dwShareMode,
        IntPtr lpSecurityAttributes, uint dwCreationDisposition,
        uint dwFlagsAndAttributes, IntPtr hTemplateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeviceIoControl(
        SafeFileHandle hDevice, uint dwIoControlCode,
        byte[]? lpInBuffer, int nInBufferSize,
        byte[]? lpOutBuffer, int nOutBufferSize,
        out uint lpBytesReturned, IntPtr lpOverlapped);

    private const uint GENERIC_READ  = 0x80000000;
    private const uint GENERIC_WRITE = 0x40000000;
    private const uint OPEN_EXISTING = 3;
    private const uint FILE_SHARE_READ  = 0x00000001;
    private const uint FILE_SHARE_WRITE = 0x00000002;

    public void Initialize()
    {
        try
        {
            _device = CreateFile(DevicePath,
                GENERIC_READ | GENERIC_WRITE,
                FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            IsAvailable = _device != null && !_device.IsInvalid;
        }
        catch
        {
            IsAvailable = false;
        }
    }

    public bool WhitelistSelf()
    {
        if (!IsAvailable || _device == null) return false;
        var exePath = Environment.ProcessPath ?? "";
        if (string.IsNullOrEmpty(exePath)) return false;
        var list = GetWhitelist();
        if (!list.Contains(exePath))
        {
            list.Add(exePath);
            return SetWhitelist(list);
        }
        return true;
    }

    public bool HideDevice(string instancePath)
    {
        if (!IsAvailable || _device == null) return false;
        var list = GetBlacklist();
        if (!list.Contains(instancePath))
        {
            list.Add(instancePath);
            if (SetBlacklist(list))
            {
                _hiddenThisSession.Add(instancePath);
                SetActive(true);
                return true;
            }
        }
        return false;
    }

    public void UnhideAll()
    {
        if (!IsAvailable || _device == null) return;
        var list = GetBlacklist();
        foreach (var d in _hiddenThisSession)
            list.Remove(d);
        SetBlacklist(list);
        _hiddenThisSession.Clear();
        if (list.Count == 0) SetActive(false);
    }

    // ── 底层 IOCTL 辅助 ─────────────────────────────────────────

    private List<string> GetWhitelist() => GetStringList(IOCTL_GET_WHITELIST);
    private bool         SetWhitelist(List<string> l) => SetStringList(IOCTL_SET_WHITELIST, l);
    private List<string> GetBlacklist() => GetStringList(IOCTL_GET_BLACKLIST);
    private bool         SetBlacklist(List<string> l) => SetStringList(IOCTL_SET_BLACKLIST, l);

    private List<string> GetStringList(uint ioctl)
    {
        var buf = new byte[65536];
        if (!DeviceIoControl(_device!, ioctl, null, 0, buf, buf.Length, out var returned, IntPtr.Zero))
            return new List<string>();
        // HidHide 返回 UTF-16LE 多字符串（以双零结尾）
        var str = System.Text.Encoding.Unicode.GetString(buf, 0, (int)returned);
        return str.Split('\0', StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    private bool SetStringList(uint ioctl, List<string> list)
    {
        var str  = string.Join('\0', list) + "\0\0";
        var buf  = System.Text.Encoding.Unicode.GetBytes(str);
        return DeviceIoControl(_device!, ioctl, buf, buf.Length, null, 0, out _, IntPtr.Zero);
    }

    private void SetActive(bool active)
    {
        var buf = BitConverter.GetBytes(active ? 1 : 0);
        DeviceIoControl(_device!, IOCTL_SET_ACTIVE, buf, buf.Length, null, 0, out _, IntPtr.Zero);
    }

    /// <summary>自动发现并隐藏游戏手柄类 HID 设备</summary>
    public bool AutoHideXInputControllers()
    {
        bool any = false;
        try
        {
            using var searcher = new System.Management.ManagementObjectSearcher(
                "SELECT * FROM Win32_PnPEntity WHERE Service='xusb22' OR Service='xboxgip' OR Description LIKE '%Xbox%' OR Description LIKE '%Betop%' OR Description LIKE '%北通%'");
            foreach (System.Management.ManagementObject obj in searcher.Get())
            {
                string id = obj["DeviceID"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(id) && HideDevice(id))
                    any = true;
            }
        }
        catch { }
        return any;
    }

    public static bool IsHidHideInstalled()
    {
        try
        {
            using var sc = new ServiceController("HidHide");
            _ = sc.Status;
            return true;
        }
        catch { return false; }
    }

    public void Dispose()
    {
        UnhideAll();
        _device?.Dispose();
    }
}
