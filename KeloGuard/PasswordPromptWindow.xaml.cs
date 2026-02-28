using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace KeloGuard;

public partial class PasswordPromptWindow : Window
{
    public string EnteredPassword => PasswordBox.Password;

    public PasswordPromptWindow(string message, System.Drawing.Icon appIcon)
    {
        InitializeComponent();
        MessageText.Text = message;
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

    private void OKButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void PasswordBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter)
        {
            DialogResult = true;
            Close();
        }
    }
}
