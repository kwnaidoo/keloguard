using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using KeloGuard;

Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);


Config.InitializeDatabase();
var db = Config.GetDatabase();

var appIcon = LoadIcon();

if (!db.HasPassword())
{
    var setupForm = new PasswordSetupForm(appIcon);
    if (setupForm.ShowDialog() != DialogResult.OK)
    {
        MessageBox.Show(
            "KeloGuard requires a password to be set up. Exiting application.",
            "KeloGuard - Setup Required",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        return;
    }

    db.SetPassword(setupForm.Password);
    db.SeedDefaultData();

    MessageBox.Show(
        "KeloGuard has been set up successfully!\n\nYour password has been saved and default protection rules have been loaded.",
        "KeloGuard - Setup Complete",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
}

[DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);
[DllImport("user32.dll")] static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

const byte VK_CONTROL = 0x11;
const byte VK_W = 0x57;
const uint KEYEVENTF_KEYUP = 0x0002;

bool CheckIfBannedKeyword(string text, out string? matchedKeyword)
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

bool CheckIfBlockedUrl(string text, out string? matchedUrl)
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

void BlockContent(IntPtr windowHandle, string browserName, string windowTitle, string triggerType, string triggerValue)
{
    if (windowHandle != IntPtr.Zero)
    {
        // Log the violation
        db.LogViolation(triggerType, triggerValue, browserName, windowTitle);

        // Bring window to foreground
        SetForegroundWindow(windowHandle);
        Thread.Sleep(100); // Brief delay to ensure window is focused

        // Send Ctrl+W to close the active tab
        keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero); // Press Ctrl
        keybd_event(VK_W, 0, 0, UIntPtr.Zero); // Press W
        keybd_event(VK_W, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // Release W
        keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero); // Release Ctrl
    }
}

bool IsAdministrator()
{
    try
    {
        var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        var principal = new System.Security.Principal.WindowsPrincipal(identity);
        return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
    }
    catch { return false; }
}

void RunAsAdmin(string arguments)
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
        MessageBox.Show($"Failed to elevate privileges: {ex.Message}", "KeloGuard - Error");
    }
}

void BlockUrlsInHosts()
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
        MessageBox.Show("Thank you for using KeloGuard! The protection is now active and monitoring for unsafe content. You may disable the protection at anytime by clicking the KeloGuard icon in your system tray.", "KeloGuard - Protection Active");
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Failed to update hosts file.\n{ex.Message}", "KeloGuard - Error");
    }
}

void UnblockUrlsInHosts()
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

Icon LoadIcon()
{
    try
    {
        if (File.Exists("images/logo.ico"))
            return new Icon("images/logo.ico");
    }
    catch { }

    return SystemIcons.Shield;
}

Image LoadLogoImage()
{
    try
    {
        if (File.Exists("images/logo-250x250.png"))
            return Image.FromFile("images/logo-250x250.png");
    }
    catch { }

    return SystemIcons.Shield.ToBitmap();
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

BlockUrlsInHosts();

var tray = new NotifyIcon
{
    Icon = appIcon,
    Visible = true,
    Text = "KeloGuard - Active Protection"
};

tray.ContextMenuStrip = TrayContextMenu.Create(tray, db, UnblockUrlsInHosts, appIcon);

tray.Click += (s, e) =>
{
    if (e is MouseEventArgs me && me.Button == MouseButtons.Left)
    {
        var controlPanel = new ControlPanelForm(tray, db, UnblockUrlsInHosts, appIcon);
        controlPanel.ShowDialog();
    }
};
tray.DoubleClick += (s, e) =>
{
    var controlPanel = new ControlPanelForm(tray, db, UnblockUrlsInHosts, appIcon);
    controlPanel.ShowDialog();
};

var mutex = new Mutex(true, "KeloGuard_SingleInstance", out bool createdNew);
if (!createdNew) return;

SystemEvents.SessionEnding += (s, e) =>
{
    var promptForm = new PasswordPromptForm("Enter password to shutdown:", appIcon);
    if (promptForm.ShowDialog() != DialogResult.OK || !db.VerifyPassword(promptForm.EnteredPassword))
        e.Cancel = true;
    else
        UnblockUrlsInHosts();
};

var timer = new System.Windows.Forms.Timer { Interval = 500 };
timer.Tick += (s, e) =>
{
    foreach (var proc in Process.GetProcesses())
    {
        try
        {
            var procName = proc.ProcessName.ToLower();
            if (!Config.Browsers.Any(b => procName.Contains(b))) continue;

            var title = proc.MainWindowTitle;

            // Check for blocked keywords
            if (CheckIfBannedKeyword(title, out string? matchedKeyword))
            {
                if (matchedKeyword != null)
                    BlockContent(proc.MainWindowHandle, proc.ProcessName, title, "Keyword", matchedKeyword);
            }
            // Check for blocked URLs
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
