using System.Windows;
using System.Windows.Media.Imaging;

namespace KeloGuard;

public partial class SnoozeProtectionWindow : Window
{
    public int SelectedMinutes { get; private set; }

    public SnoozeProtectionWindow(System.Drawing.Icon appIcon)
    {
        InitializeComponent();

        try
        {
            if (System.IO.File.Exists("images/logo.ico"))
                Icon = new BitmapImage(new Uri(System.IO.Path.GetFullPath("images/logo.ico")));
        }
        catch { }
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedMinutes = DurationComboBox.SelectedIndex switch
        {
            0 => 30,
            1 => 60,
            2 => 180,
            3 => 360,
            4 => 480,
            _ => 30
        };
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
