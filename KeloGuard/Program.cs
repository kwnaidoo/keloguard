using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using KeloGuard;

// Enable high DPI support for proper scaling on multiple displays
Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);

// Initialize database
Config.InitializeDatabase();
var db = Config.GetDatabase();

// Check if this is first-time setup
if (!db.HasPassword())
{
    var setupForm = new PasswordSetupForm(null);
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

[DllImport("user32.dll")] static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
const uint WM_CLOSE = 0x0010;

bool CheckIfBannedKeyword(string text)
{
    if (string.IsNullOrEmpty(text)) return false;
    var lower = text.ToLower();
    return Config.BlockedTerms.Any(term => lower.Contains(term));
}

void BlockContent(IntPtr windowHandle)
{
    if (windowHandle != IntPtr.Zero)
        PostMessage(windowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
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
        var result = MessageBox.Show(
            "KeloGuard needs administrator privileges to block harmful websites.\n\nClick OK to grant permission.",
            "KeloGuard - Permission Required",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Warning);

        if (result == DialogResult.OK)
        {
            RunAsAdmin("/block");
            Application.Exit();
        }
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

Icon? LoadIcon()
{
    try
    {
        if (File.Exists("images/logo.ico"))
            return new Icon("images/logo.ico");
        return null;
    }
    catch { return null; }
}

// Handle command-line arguments for elevated operations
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

        // Restart the main app without elevation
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

var appIcon = LoadIcon();
var trayIcon = appIcon ?? SystemIcons.Shield;
var tray = new NotifyIcon
{
    Icon = trayIcon,
    Visible = true,
    Text = "KeloGuard - Active Protection"
};

// Create context menu for right-click
var contextMenu = new ContextMenuStrip();
contextMenu.Items.Add("Open Control Panel", null, (s, e) =>
{
    var controlPanel = new ControlPanelForm(tray, db, UnblockUrlsInHosts, appIcon);
    controlPanel.ShowDialog();
});
contextMenu.Items.Add("About KeloGuard", null, (s, e) =>
{
    var aboutForm = new AboutForm(appIcon);
    aboutForm.ShowDialog();
});
contextMenu.Items.Add(new ToolStripSeparator());
contextMenu.Items.Add("Exit (Protection Remains)", null, (s, e) =>
{
    var promptForm = new PasswordPromptForm("Enter password to exit:", appIcon);
    if (promptForm.ShowDialog() == DialogResult.OK && db.VerifyPassword(promptForm.EnteredPassword))
    {
        tray.Visible = false;
        Application.Exit();
    }
});
contextMenu.Items.Add("Exit and Disable Protection", null, (s, e) =>
{
    var promptForm = new PasswordPromptForm("Enter password to exit and disable protection:", appIcon);
    if (promptForm.ShowDialog() == DialogResult.OK && db.VerifyPassword(promptForm.EnteredPassword))
    {
        UnblockUrlsInHosts();
        tray.Visible = false;
        Application.Exit();
    }
});

tray.ContextMenuStrip = contextMenu;

// Left-click or double-click opens control panel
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
            if (CheckIfBannedKeyword(title))
                BlockContent(proc.MainWindowHandle);
        }
        catch { }
    }
};
timer.Start();

Application.Run();
