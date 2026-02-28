using System.Windows;
using System.Windows.Media.Imaging;

namespace KeloGuard;

public partial class ChangePasswordWindow : Window
{
    private readonly DatabaseService database;

    public ChangePasswordWindow(DatabaseService database, System.Drawing.Icon appIcon)
    {
        this.database = database;
        InitializeComponent();
        LoadIcon(appIcon);
        CurrentPasswordBox.Focus();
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

    private void ChangeButton_Click(object sender, RoutedEventArgs e)
    {
        // Verify current password
        if (!database.VerifyPassword(CurrentPasswordBox.Password))
        {
            System.Windows.MessageBox.Show(
                "Current password is incorrect.",
                "KeloGuard - Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
            CurrentPasswordBox.Clear();
            CurrentPasswordBox.Focus();
            return;
        }

        // Validate new password
        if (string.IsNullOrWhiteSpace(NewPasswordBox.Password))
        {
            System.Windows.MessageBox.Show(
                "Please enter a new password.",
                "KeloGuard - Validation Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
            return;
        }

        if (NewPasswordBox.Password.Length < 6)
        {
            System.Windows.MessageBox.Show(
                "New password must be at least 6 characters long.",
                "KeloGuard - Validation Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
            return;
        }

        if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
        {
            System.Windows.MessageBox.Show(
                "New passwords do not match. Please try again.",
                "KeloGuard - Validation Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
            ConfirmPasswordBox.Clear();
            ConfirmPasswordBox.Focus();
            return;
        }

        // Change password
        database.SetPassword(NewPasswordBox.Password);

        System.Windows.MessageBox.Show(
            "Password has been changed successfully!",
            "KeloGuard - Success",
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Information);

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
