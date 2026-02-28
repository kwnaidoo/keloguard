namespace KeloGuard;

public partial class PasswordPromptForm : Form
{
    private readonly Icon appIcon;

    public string EnteredPassword { get; private set; } = string.Empty;

    public PasswordPromptForm(string message, Icon appIcon)
    {
        this.appIcon = appIcon;
        InitializeComponent();

        messageLabel.Text = message;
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

    private void okBtn_Click(object sender, EventArgs e)
    {
        EnteredPassword = passwordTextBox.Text;
        DialogResult = DialogResult.OK;
        Close();
    }
}
