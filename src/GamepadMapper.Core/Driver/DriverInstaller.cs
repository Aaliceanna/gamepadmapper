using System.Diagnostics;
using System.ServiceProcess;
using GamepadMapper.Core.Output;

namespace GamepadMapper.Core.Driver;

/// <summary>驱动安装检测与引导</summary>
public static class DriverInstaller
{
    // ── Interception ────────────────────────────────────────────

    /// <summary>检测 Interception 驱动是否已安装</summary>
    public static bool IsInterceptionInstalled()
    {
        // 方法1: 尝试通过服务检测
        try
        {
            using var sc = new ServiceController("keyboard_filter");
            _ = sc.Status;
            return true;
        }
        catch { }

        // 方法2: 尝试创建上下文
        try
        {
            var ctx = InterceptionNative.interception_create_context();
            if (ctx != IntPtr.Zero)
            {
                InterceptionNative.interception_destroy_context(ctx);
                return true;
            }
        }
        catch { }

        return false;
    }

    /// <summary>静默安装 Interception 驱动（搜索 install-interception.exe）</summary>
    public static async Task<bool> InstallInterceptionAsync()
    {
        try
        {
            var exeDir = AppContext.BaseDirectory;
            // 在多个位置搜索安装器
            var candidates = new[]
            {
                Path.Combine(exeDir, "install-interception.exe"),
                Path.Combine(exeDir, "drivers", "install-interception.exe"),
            };
            var installer = candidates.FirstOrDefault(File.Exists);
            if (installer == null) return false;

            var psi = new ProcessStartInfo(installer, "/install")
            {
                UseShellExecute = true,
                Verb            = "runas",
                WindowStyle     = ProcessWindowStyle.Hidden,
            };
            var proc = Process.Start(psi);
            if (proc == null) return false;
            await proc.WaitForExitAsync();
            return proc.ExitCode == 0;
        }
        catch { return false; }
    }

    // ── HidHide ─────────────────────────────────────────────────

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

    public static void OpenHidHideDownload()
        => Process.Start(new ProcessStartInfo(
            "https://github.com/nefarius/HidHide/releases/latest")
            { UseShellExecute = true });

    public static void OpenInterceptionDownload()
        => Process.Start(new ProcessStartInfo(
            "https://github.com/oblitum/Interception/releases")
            { UseShellExecute = true });
}
