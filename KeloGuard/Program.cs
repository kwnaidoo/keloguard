using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using KeloGuard;
using System.Windows.Forms;
using WpfApp = System.Windows.Application;

class Program
{
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    const byte VK_CONTROL = 0x11;
    const byte VK_W = 0x57;
    const uint KEYEVENTF_KEYUP = 0x0002;

    static DatabaseService db = null!;
    static bool isSnoozed = false;
    static DateTime snoozeEndTime = DateTime.MinValue;
    static System.Windows.Forms.Timer? snoozeTimer = null;
    static NotifyIcon tray = null!;

    [STAThread]
    static void Main()
    {
        // Initialize Windows Forms
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Initialize WPF
        var wpfApp = new WpfApp();

        Config.InitializeDatabase();
        db = Config.GetDatabase();

        var appIcon = LoadIcon();

        if (!db.HasPassword())
        {
            var setupWindow = new PasswordSetupWindow(appIcon);
            if (setupWindow.ShowDialog() != true)
            {
                System.Windows.MessageBox.Show(
                    "KeloGuard requires a password to be set up. Exiting application.",
                    "KeloGuard - Setup Required",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            db.SetPassword(setupWindow.Password);
            db.SeedDefaultData();

            System.Windows.MessageBox.Show(
                "KeloGuard has been set up successfully!\n\nYour password has been saved and default protection rules have been loaded.",
                "KeloGuard - Setup Complete",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        var cmdArgs = Environment.GetCommandLineArgs();
        if (cmdArgs.Length > 1)
        {
            if (cmdArgs[1] == "/block" && IsAdministrator())
            {
                try
                {
                    var hosts = File.Exists(Config.HostsPath) ? File.ReadAllLines(Config.HostsPath).ToList() : new List<string>();
                    hosts.RemoveAll(line => line.Contains(Config.HostsMarker));
                    hosts.Add($"\n{Config.HostsMarker} - START");
                    foreach (var url in Config.BlockedUrls)
                        hosts.Add($"127.0.0.1 {url} {Config.HostsMarker}");
                    hosts.Add($"{Config.HostsMarker} - END");
                    File.WriteAllLines(Config.HostsPath, hosts);
                }
                catch { }

                Process.Start(new ProcessStartInfo
                {
                    FileName = Environment.ProcessPath ?? Application.ExecutablePath,
                    UseShellExecute = true
                });
                return;
            }
            else if (cmdArgs[1] == "/unblock" && IsAdministrator())
            {
                try
                {
                    if (File.Exists(Config.HostsPath))
                    {
                        var hosts = File.ReadAllLines(Config.HostsPath).Where(line => !line.Contains(Config.HostsMarker)).ToArray();
                        File.WriteAllLines(Config.HostsPath, hosts);
                    }
                }
                catch { }
                return;
            }
        }

        BlockUrlsInHosts(appIcon);

        tray = new NotifyIcon
        {
            Icon = appIcon,
            Visible = true,
            Text = "KeloGuard - Active Protection"
        };

        tray.ContextMenuStrip = TrayContextMenu.Create(tray, db, UnblockUrlsInHosts, appIcon, ActivateSnooze);

        tray.Click += (s, e) =>
        {
            if (e is MouseEventArgs me && me.Button == MouseButtons.Left)
            {
                var controlPanel = new ControlPanelWindow(tray, db, UnblockUrlsInHosts, appIcon, ActivateSnooze);
                controlPanel.ShowDialog();
            }
        };
        tray.DoubleClick += (s, e) =>
        {
            var controlPanel = new ControlPanelWindow(tray, db, UnblockUrlsInHosts, appIcon, ActivateSnooze);
            controlPanel.ShowDialog();
        };

        var mutex = new Mutex(true, "KeloGuard_SingleInstance", out bool createdNew);
        if (!createdNew) return;

        SystemEvents.SessionEnding += (s, e) =>
        {
            var promptWindow = new PasswordPromptWindow("Enter password to shutdown:", appIcon);
            if (promptWindow.ShowDialog() != true || !db.VerifyPassword(promptWindow.EnteredPassword))
                e.Cancel = true;
            else
                UnblockUrlsInHosts();
        };

        var timer = new System.Windows.Forms.Timer { Interval = 500 };
        timer.Tick += (s, e) =>
        {
            // Skip monitoring when snoozed
            if (isSnoozed) return;

            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    var procName = proc.ProcessName.ToLower();
                    if (!Config.Browsers.Any(b => procName.Contains(b))) continue;

                    var title = proc.MainWindowTitle;

                    if (CheckIfBannedKeyword(title, out string? matchedKeyword))
                    {
                        if (matchedKeyword != null)
                            BlockContent(proc.MainWindowHandle, proc.ProcessName, title, "Keyword", matchedKeyword);
                    }
                    else if (CheckIfBlockedUrl(title, out string? matchedUrl))
                    {
                        if (matchedUrl != null)
                            BlockContent(proc.MainWindowHandle, proc.ProcessName, title, "URL", matchedUrl);
                    }
                }
                catch { }
            }
        };
        timer.Start();

        Application.Run();
    }

    static bool CheckIfBannedKeyword(string text, out string? matchedKeyword)
    {
        matchedKeyword = null;
        if (string.IsNullOrEmpty(text)) return false;
        var lower = text.ToLower();

        foreach (var term in Config.BlockedTerms)
        {
            if (lower.Contains(term))
            {
                matchedKeyword = term;
                return true;
            }
        }

        return false;
    }

    static bool CheckIfBlockedUrl(string text, out string? matchedUrl)
    {
        matchedUrl = null;
        if (string.IsNullOrEmpty(text)) return false;
        var lower = text.ToLower();

        foreach (var url in Config.BlockedUrls)
        {
            if (lower.Contains(url))
            {
                matchedUrl = url;
                return true;
            }
        }

        return false;
    }

    static void BlockContent(IntPtr windowHandle, string browserName, string windowTitle, string triggerType, string triggerValue)
    {
        if (windowHandle != IntPtr.Zero)
        {
            db.LogViolation(triggerType, triggerValue, browserName, windowTitle);

            SetForegroundWindow(windowHandle);
            Thread.Sleep(100);

            keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
            keybd_event(VK_W, 0, 0, UIntPtr.Zero);
            keybd_event(VK_W, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
        }
    }

    static bool IsAdministrator()
    {
        try
        {
            var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
            var principal = new System.Security.Principal.WindowsPrincipal(identity);
            return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        }
        catch { return false; }
    }

    static void RunAsAdmin(string arguments)
    {
        try
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = Environment.ProcessPath ?? Application.ExecutablePath,
                Arguments = arguments,
                UseShellExecute = true,
                Verb = "runas"
            };
            Process.Start(processInfo);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Failed to elevate privileges: {ex.Message}", "KeloGuard - Error");
        }
    }

    static void BlockUrlsInHosts(System.Drawing.Icon appIcon)
    {
        if (!IsAdministrator())
        {
            RunAsAdmin("/block");
            Application.Exit();
            return;
        }

        try
        {
            var hosts = File.Exists(Config.HostsPath) ? File.ReadAllLines(Config.HostsPath).ToList() : new List<string>();
            hosts.RemoveAll(line => line.Contains(Config.HostsMarker));
            hosts.Add($"\n{Config.HostsMarker} - START");
            foreach (var url in Config.BlockedUrls)
                hosts.Add($"127.0.0.1 {url} {Config.HostsMarker}");
            hosts.Add($"{Config.HostsMarker} - END");

            File.WriteAllLines(Config.HostsPath, hosts);
            System.Windows.MessageBox.Show("Thank you for using KeloGuard! The protection is now active and monitoring for unsafe content. You may disable the protection at anytime by clicking the KeloGuard icon in your system tray.", "KeloGuard - Protection Active");
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Failed to update hosts file.\n{ex.Message}", "KeloGuard - Error");
        }
    }

    static void UnblockUrlsInHosts()
    {
        if (!IsAdministrator())
        {
            RunAsAdmin("/unblock");
            return;
        }

        try
        {
            if (File.Exists(Config.HostsPath))
            {
                var hosts = File.ReadAllLines(Config.HostsPath).Where(line => !line.Contains(Config.HostsMarker)).ToArray();
                File.WriteAllLines(Config.HostsPath, hosts);
            }
        }
        catch { }
    }

    static System.Drawing.Icon LoadIcon()
    {
        try
        {
            if (File.Exists("images/logo.ico"))
                return new System.Drawing.Icon("images/logo.ico");
        }
        catch { }

        return SystemIcons.Shield;
    }

    static void ActivateSnooze(int minutes)
    {
        isSnoozed = true;
        snoozeEndTime = DateTime.Now.AddMinutes(minutes);

        UnblockUrlsInHosts();

        tray.Text = $"KeloGuard - Snoozed until {snoozeEndTime:HH:mm}";

        if (snoozeTimer != null)
        {
            snoozeTimer.Stop();
            snoozeTimer.Dispose();
        }

        snoozeTimer = new System.Windows.Forms.Timer { Interval = 60000 };
        snoozeTimer.Tick += (s, e) =>
        {
            if (DateTime.Now >= snoozeEndTime)
            {
                DeactivateSnooze();
            }
            else
            {
                tray.Text = $"KeloGuard - Snoozed until {snoozeEndTime:HH:mm}";
            }
        };
        snoozeTimer.Start();

        System.Windows.MessageBox.Show(
            $"Protection has been snoozed until {snoozeEndTime:HH:mm}.\n\nAll blocked sites are now accessible and monitoring is paused.",
            "KeloGuard - Protection Snoozed",
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Information);
    }

    static void DeactivateSnooze()
    {
        isSnoozed = false;
        snoozeEndTime = DateTime.MinValue;

        if (snoozeTimer != null)
        {
            snoozeTimer.Stop();
            snoozeTimer.Dispose();
            snoozeTimer = null;
        }

        BlockUrlsInHosts(LoadIcon());

        tray.Text = "KeloGuard - Active Protection";
    }
}
