namespace KeloGuard;

public partial class PasswordPromptForm : Form
{
    private readonly Icon? appIcon;

    public string EnteredPassword { get; private set; } = string.Empty;

    public PasswordPromptForm(string message, Icon? appIcon)
    {
        this.appIcon = appIcon;
        InitializeComponent();

        messageLabel.Text = message;

        if (appIcon != null)
        {
            Icon = appIcon;
            iconBox.Image = appIcon.ToBitmap();
        }
    }

    private void okBtn_Click(object sender, EventArgs e)
    {
        EnteredPassword = passwordTextBox.Text;
        DialogResult = DialogResult.OK;
        Close();
    }
}
