namespace KeloGuard;

public partial class PasswordSetupForm : Form
{
    private readonly Icon? appIcon;
    private Label titleLabel = null!;
    private Label instructionLabel = null!;
    private Label passwordLabel = null!;
    private TextBox passwordTextBox = null!;
    private Label confirmLabel = null!;
    private TextBox confirmTextBox = null!;
    private Button createBtn = null!;
    private PictureBox iconBox = null!;

    public string Password { get; private set; } = string.Empty;

    public PasswordSetupForm(Icon? appIcon)
    {
        this.appIcon = appIcon;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        // Form settings
        Text = "KeloGuard - First Time Setup";
        Size = new Size(500, 400);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(245, 245, 245);

        if (appIcon != null)
            Icon = appIcon;

        // Icon
        iconBox = new PictureBox
        {
            Location = new Point(210, 20),
            Size = new Size(80, 80),
            SizeMode = PictureBoxSizeMode.Zoom
        };
        if (appIcon != null)
            iconBox.Image = appIcon.ToBitmap();
        Controls.Add(iconBox);

        // Title
        titleLabel = new Label
        {
            Text = "Welcome to KeloGuard",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 51, 51),
            AutoSize = true,
            Location = new Point(120, 110)
        };
        Controls.Add(titleLabel);

        // Instruction
        instructionLabel = new Label
        {
            Text = "Please create a password to protect your settings.\nThis password will be required to modify or disable protection.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(85, 85, 85),
            Location = new Point(50, 150),
            Size = new Size(400, 50),
            TextAlign = ContentAlignment.MiddleCenter
        };
        Controls.Add(instructionLabel);

        // Password label
        passwordLabel = new Label
        {
            Text = "Password:",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(51, 51, 51),
            Location = new Point(80, 220),
            AutoSize = true
        };
        Controls.Add(passwordLabel);

        // Password textbox
        passwordTextBox = new TextBox
        {
            Location = new Point(80, 245),
            Size = new Size(340, 30),
            Font = new Font("Segoe UI", 11),
            UseSystemPasswordChar = true
        };
        Controls.Add(passwordTextBox);

        // Confirm label
        confirmLabel = new Label
        {
            Text = "Confirm Password:",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(51, 51, 51),
            Location = new Point(80, 285),
            AutoSize = true
        };
        Controls.Add(confirmLabel);

        // Confirm textbox
        confirmTextBox = new TextBox
        {
            Location = new Point(80, 310),
            Size = new Size(340, 30),
            Font = new Font("Segoe UI", 11),
            UseSystemPasswordChar = true
        };
        Controls.Add(confirmTextBox);

        // Create button
        createBtn = new Button
        {
            Text = "Create Password",
            Location = new Point(170, 355),
            Size = new Size(160, 35),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            BackColor = Color.FromArgb(76, 175, 80),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        createBtn.FlatAppearance.BorderSize = 0;
        createBtn.Click += CreateBtn_Click;
        Controls.Add(createBtn);

        ResumeLayout(false);
        PerformLayout();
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
}
