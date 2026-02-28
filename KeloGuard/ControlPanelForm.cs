namespace KeloGuard;

public partial class ControlPanelForm : Form
{
    private readonly NotifyIcon tray;
    private readonly DatabaseService database;
    private readonly Action unblockUrlsAction;
    private readonly Icon appIcon;

    public ControlPanelForm(NotifyIcon tray, DatabaseService database, Action unblockUrlsAction, Icon appIcon)
    {
        this.tray = tray;
        this.database = database;
        this.unblockUrlsAction = unblockUrlsAction;
        this.appIcon = appIcon;

        InitializeComponent();

        Icon = appIcon;
    }

    private void viewLogBtn_Click(object sender, EventArgs e)
    {
        var logForm = new ViolationLogForm(database, appIcon);
        logForm.ShowDialog();
    }

    private void changePasswordBtn_Click(object sender, EventArgs e)
    {
        var changePasswordForm = new ChangePasswordForm(database, appIcon);
        changePasswordForm.ShowDialog();
    }

    private void stopProtectionBtn_Click(object sender, EventArgs e)
    {
        var promptForm = new PasswordPromptForm("Enter password to stop protection and exit:", appIcon);
        if (promptForm.ShowDialog() == DialogResult.OK && database.VerifyPassword(promptForm.EnteredPassword))
        {
            var confirmResult = MessageBox.Show(
                "Are you sure you want to stop protection and exit?\n\nThis will remove all website blocks and close the application.",
                "KeloGuard - Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                unblockUrlsAction();
                tray.Visible = false;
                Application.Exit();
            }
        }
    }

    private void aboutBtn_Click(object sender, EventArgs e)
    {
        var aboutForm = new AboutForm(appIcon);
        aboutForm.ShowDialog();
    }

    private void closeBtn_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void ControlPanelForm_Load(object sender, EventArgs e)
    {

    }
}
