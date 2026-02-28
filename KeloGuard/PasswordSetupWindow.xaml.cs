using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace KeloGuard;

public partial class PasswordSetupWindow : Window
{
    public string Password => PasswordBox.Password;

    public PasswordSetupWindow(System.Drawing.Icon appIcon)
    {
        InitializeComponent();
        LoadIcon(appIcon);
        PasswordBox.Focus();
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

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        ValidateAndCreate();
    }

    private void ConfirmPasswordBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter)
            ValidateAndCreate();
    }

    private void ValidateAndCreate()
    {
        if (string.IsNullOrWhiteSpace(PasswordBox.Password))
        {
            System.Windows.MessageBox.Show(
                "Please enter a password.",
                "KeloGuard - Validation Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
            return;
        }

        if (PasswordBox.Password.Length < 6)
        {
            System.Windows.MessageBox.Show(
                "Password must be at least 6 characters long.",
                "KeloGuard - Validation Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
            return;
        }

        if (PasswordBox.Password != ConfirmPasswordBox.Password)
        {
            System.Windows.MessageBox.Show(
                "Passwords do not match. Please try again.",
                "KeloGuard - Validation Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
            ConfirmPasswordBox.Clear();
            ConfirmPasswordBox.Focus();
            return;
        }

        DialogResult = true;
        Close();
    }
}
