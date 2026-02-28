namespace KeloGuard;

public partial class ControlPanelForm : Form
{
    private readonly NotifyIcon tray;
    private readonly DatabaseService database;
    private readonly Action unblockUrlsAction;
    private readonly Icon? appIcon;

    public ControlPanelForm(NotifyIcon tray, DatabaseService database, Action unblockUrlsAction, Icon? appIcon)
    {
        this.tray = tray;
        this.database = database;
        this.unblockUrlsAction = unblockUrlsAction;
        this.appIcon = appIcon;

        InitializeComponent();

        if (appIcon != null) Icon = appIcon;
    }

    private void exitBtn_Click(object sender, EventArgs e)
    {
        var promptForm = new PasswordPromptForm("Enter password to exit:", appIcon);
        if (promptForm.ShowDialog() == DialogResult.OK && database.VerifyPassword(promptForm.EnteredPassword))
        {
            tray.Visible = false;
            Application.Exit();
        }
    }

    private void exitAndDisableBtn_Click(object sender, EventArgs e)
    {
        var promptForm = new PasswordPromptForm("Enter password to exit and disable protection:", appIcon);
        if (promptForm.ShowDialog() == DialogResult.OK && database.VerifyPassword(promptForm.EnteredPassword))
        {
            unblockUrlsAction();
            tray.Visible = false;
            Application.Exit();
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
