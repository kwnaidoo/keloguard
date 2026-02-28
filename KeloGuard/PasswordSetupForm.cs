namespace KeloGuard;

public partial class PasswordSetupForm : Form
{
    private readonly Icon appIcon;

    public string Password { get; private set; } = string.Empty;

    public PasswordSetupForm(Icon appIcon)
    {
        this.appIcon = appIcon;
        InitializeComponent();
        ConfigureControls();

        // Set icon after InitializeComponent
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

    private void ConfigureControls()
    {
        // Form settings
        Size = new Size(500, 450);
        BackColor = Color.FromArgb(245, 245, 245);

        // Icon
        iconBox.Location = new Point(210, 20);
        iconBox.Size = new Size(80, 80);

        // Title
        titleLabel.Text = "Welcome to KeloGuard";
        titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(51, 51, 51);
        titleLabel.AutoSize = true;
        titleLabel.Location = new Point(120, 110);

        // Instruction
        instructionLabel.Text = "Please create a password to protect your settings.\nThis password will be required to modify or disable protection.";
        instructionLabel.Font = new Font("Segoe UI", 9.5f);
        instructionLabel.ForeColor = Color.FromArgb(85, 85, 85);
        instructionLabel.Location = new Point(50, 150);
        instructionLabel.Size = new Size(400, 50);
        instructionLabel.TextAlign = ContentAlignment.MiddleCenter;

        // Password label
        passwordLabel.Text = "Password:";
        passwordLabel.Font = new Font("Segoe UI", 10);
        passwordLabel.ForeColor = Color.FromArgb(51, 51, 51);
        passwordLabel.Location = new Point(80, 220);
        passwordLabel.AutoSize = true;

        // Password textbox
        passwordTextBox.Location = new Point(80, 245);
        passwordTextBox.Size = new Size(340, 30);
        passwordTextBox.Font = new Font("Segoe UI", 11);
        passwordTextBox.UseSystemPasswordChar = true;

        // Confirm label
        confirmLabel.Text = "Confirm Password:";
        confirmLabel.Font = new Font("Segoe UI", 10);
        confirmLabel.ForeColor = Color.FromArgb(51, 51, 51);
        confirmLabel.Location = new Point(80, 285);
        confirmLabel.AutoSize = true;

        // Confirm textbox
        confirmTextBox.Location = new Point(80, 310);
        confirmTextBox.Size = new Size(340, 30);
        confirmTextBox.Font = new Font("Segoe UI", 11);
        confirmTextBox.UseSystemPasswordChar = true;

        // Create button
        createBtn.Text = "Create Password";
        createBtn.Location = new Point(170, 355);
        createBtn.Size = new Size(160, 30);
    }

    private void CreateBtn_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(passwordTextBox.Text))
        {
            MessageBox.Show(
                "Please enter a password.",
                "KeloGuard - Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (passwordTextBox.Text.Length < 6)
        {
            MessageBox.Show(
                "Password must be at least 6 characters long.",
                "KeloGuard - Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (passwordTextBox.Text != confirmTextBox.Text)
        {
            MessageBox.Show(
                "Passwords do not match. Please try again.",
                "KeloGuard - Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            confirmTextBox.Clear();
            return;
        }

        Password = passwordTextBox.Text;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void PasswordSetupForm_Load(object sender, EventArgs e)
    {

    }
}
