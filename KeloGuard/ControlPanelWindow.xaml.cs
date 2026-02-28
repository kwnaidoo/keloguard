using System.Windows;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using MessageBox = System.Windows.MessageBox;

namespace KeloGuard;

public partial class ControlPanelWindow : Window
{
    private readonly NotifyIcon tray;
    private readonly DatabaseService database;
    private readonly Action unblockUrlsAction;
    private readonly System.Drawing.Icon appIcon;
    private readonly Action<int>? onSnooze;

    public ControlPanelWindow(NotifyIcon tray, DatabaseService database, Action unblockUrlsAction, System.Drawing.Icon appIcon, Action<int>? onSnooze = null)
    {
        this.tray = tray;
        this.database = database;
        this.unblockUrlsAction = unblockUrlsAction;
        this.appIcon = appIcon;
        this.onSnooze = onSnooze;

        InitializeComponent();
        LoadIcon(appIcon);
    }

    private void LoadIcon(System.Drawing.Icon appIcon)
    {
        try
        {
            LogoImage.Source = new BitmapImage(new Uri("pack://application:,,,/images/logo-250x250.png"));
            if (System.IO.File.Exists("images/logo.ico"))
                Icon = new BitmapImage(new Uri(System.IO.Path.GetFullPath("images/logo.ico")));
        }
        catch { }
    }

    private void SnoozeProtectionButton_Click(object sender, RoutedEventArgs e)
    {
        var snoozeWindow = new SnoozeProtectionWindow(appIcon);
        if (snoozeWindow.ShowDialog() == true && onSnooze != null)
        {
            onSnooze(snoozeWindow.SelectedMinutes);
        }
    }

    private void ViewLogButton_Click(object sender, RoutedEventArgs e)
    {
        var logWindow = new ViolationLogWindow(database, appIcon);
        logWindow.ShowDialog();
    }

    private void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
    {
        var changePasswordWindow = new ChangePasswordWindow(database, appIcon);
        changePasswordWindow.ShowDialog();
    }

    private void AboutButton_Click(object sender, RoutedEventArgs e)
    {
        var aboutWindow = new AboutWindow(appIcon);
        aboutWindow.ShowDialog();
    }

    private void StopProtectionButton_Click(object sender, RoutedEventArgs e)
    {
        var promptWindow = new PasswordPromptWindow("Enter password to stop protection and exit:", appIcon);
        if (promptWindow.ShowDialog() == true && database.VerifyPassword(promptWindow.EnteredPassword))
        {
            var confirmResult = MessageBox.Show(
                "Are you sure you want to stop protection and exit?\n\nThis will remove all website blocks and close the application.",
                "KeloGuard - Confirm",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmResult == MessageBoxResult.Yes)
            {
                unblockUrlsAction();
                tray.Visible = false;
                System.Windows.Application.Current.Shutdown();
            }
        }
    }
}
