using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace KeloGuard;

public partial class AboutWindow : Window
{
    public AboutWindow(System.Drawing.Icon appIcon)
    {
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

    private void WebsiteLink_Click(object sender, MouseButtonEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("https://kevincoder.co.za") { UseShellExecute = true });
        }
        catch { }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
