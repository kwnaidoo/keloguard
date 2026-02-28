using System.Diagnostics;

namespace KeloGuard;

public partial class AboutForm : Form
{
    private readonly Icon? appIcon;

    public AboutForm(Icon? appIcon)
    {
        this.appIcon = appIcon;
        InitializeComponent();

        if (appIcon != null)
        {
            Icon = appIcon;
            iconBox.Image = appIcon.ToBitmap();
        }
    }

    private void linkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("https://kevincoder.co.za") { UseShellExecute = true });
    }
}
