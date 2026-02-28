using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace KeloGuard;

public static class TrayContextMenu
{
    public static ContextMenuStrip Create(
        NotifyIcon tray,
        DatabaseService db,
        Action unblockUrlsInHosts,
        Icon appIcon,
        Action<int> onSnooze)
    {
        var contextMenu = new ContextMenuStrip();

        contextMenu.Items.Add("Open Control Panel", null, (s, e) =>
        {
            var controlPanel = new ControlPanelWindow(tray, db, unblockUrlsInHosts, appIcon);
            controlPanel.ShowDialog();
        });

        contextMenu.Items.Add("Snooze Protection...", null, (s, e) =>
        {
            var snoozeWindow = new SnoozeProtectionWindow(appIcon);
            if (snoozeWindow.ShowDialog() == true)
            {
                onSnooze(snoozeWindow.SelectedMinutes);
            }
        });

        contextMenu.Items.Add("About KeloGuard", null, (s, e) =>
        {
            var aboutWindow = new AboutWindow(appIcon);
            aboutWindow.ShowDialog();
        });

        return contextMenu;
    }
}
