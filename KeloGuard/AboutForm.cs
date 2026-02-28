using System.Diagnostics;

namespace KeloGuard;

public partial class AboutForm : Form
{
    private readonly Icon appIcon;

    public AboutForm(Icon appIcon)
    {
        this.appIcon = appIcon;
        InitializeComponent();

        Icon = appIcon;
        iconBox.Image = LoadLogoImage();
    }

    private Image LoadLogoImage()
    {
        try
        {
            if (File.Exists("images/logo-250x250.png"))
                return Image.FromFile("images/logo-250x250.png");
        }
        catch { }

        return appIcon.ToBitmap();
    }

    private void linkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("https://kevincoder.co.za") { UseShellExecute = true });
    }

    private void descLabel_Click(object sender, EventArgs e)
    {

    }
}
