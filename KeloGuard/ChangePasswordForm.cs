namespace KeloGuard;

public partial class ChangePasswordForm : Form
{
    private readonly DatabaseService database;
    private readonly Icon appIcon;

    public ChangePasswordForm(DatabaseService database, Icon appIcon)
    {
        this.database = database;
        this.appIcon = appIcon;
        InitializeComponent();
        ConfigureControls();
    }

    private void ConfigureControls()
    {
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

    private void changeBtn_Click(object sender, EventArgs e)
    {
        // Verify current password
        if (!database.VerifyPassword(currentPasswordTextBox.Text))
        {
            MessageBox.Show(
                "Current password is incorrect.",
                "KeloGuard - Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            currentPasswordTextBox.Clear();
            currentPasswordTextBox.Focus();
            return;
        }

        // Validate new password
        if (string.IsNullOrWhiteSpace(newPasswordTextBox.Text))
        {
            MessageBox.Show(
                "Please enter a new password.",
                "KeloGuard - Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (newPasswordTextBox.Text.Length < 6)
        {
            MessageBox.Show(
                "New password must be at least 6 characters long.",
                "KeloGuard - Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (newPasswordTextBox.Text != confirmPasswordTextBox.Text)
        {
            MessageBox.Show(
                "New passwords do not match. Please try again.",
                "KeloGuard - Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            confirmPasswordTextBox.Clear();
            return;
        }

        // Change password
        database.SetPassword(newPasswordTextBox.Text);

        MessageBox.Show(
            "Password has been changed successfully!",
            "KeloGuard - Success",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void cancelBtn_Click(object sender, EventArgs e)
    {
        Close();
    }
}
