namespace KeloGuard
{
    partial class ChangePasswordForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            iconBox = new PictureBox();
            titleLabel = new Label();
            currentPasswordLabel = new Label();
            currentPasswordTextBox = new TextBox();
            newPasswordLabel = new Label();
            newPasswordTextBox = new TextBox();
            confirmPasswordLabel = new Label();
            confirmPasswordTextBox = new TextBox();
            changeBtn = new Button();
            cancelBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)iconBox).BeginInit();
            SuspendLayout();
            //
            // iconBox
            //
            iconBox.Location = new Point(210, 20);
            iconBox.Name = "iconBox";
            iconBox.Size = new Size(80, 80);
            iconBox.SizeMode = PictureBoxSizeMode.Zoom;
            iconBox.TabIndex = 0;
            iconBox.TabStop = false;
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(51, 51, 51);
            titleLabel.Location = new Point(140, 110);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(220, 30);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Change Password";
            //
            // currentPasswordLabel
            //
            currentPasswordLabel.AutoSize = true;
            currentPasswordLabel.Font = new Font("Segoe UI", 10F);
            currentPasswordLabel.ForeColor = Color.FromArgb(51, 51, 51);
            currentPasswordLabel.Location = new Point(80, 160);
            currentPasswordLabel.Name = "currentPasswordLabel";
            currentPasswordLabel.Size = new Size(130, 19);
            currentPasswordLabel.TabIndex = 2;
            currentPasswordLabel.Text = "Current Password:";
            //
            // currentPasswordTextBox
            //
            currentPasswordTextBox.Font = new Font("Segoe UI", 11F);
            currentPasswordTextBox.Location = new Point(80, 185);
            currentPasswordTextBox.Name = "currentPasswordTextBox";
            currentPasswordTextBox.Size = new Size(340, 27);
            currentPasswordTextBox.TabIndex = 3;
            currentPasswordTextBox.UseSystemPasswordChar = true;
            //
            // newPasswordLabel
            //
            newPasswordLabel.AutoSize = true;
            newPasswordLabel.Font = new Font("Segoe UI", 10F);
            newPasswordLabel.ForeColor = Color.FromArgb(51, 51, 51);
            newPasswordLabel.Location = new Point(80, 230);
            newPasswordLabel.Name = "newPasswordLabel";
            newPasswordLabel.Size = new Size(110, 19);
            newPasswordLabel.TabIndex = 4;
            newPasswordLabel.Text = "New Password:";
            //
            // newPasswordTextBox
            //
            newPasswordTextBox.Font = new Font("Segoe UI", 11F);
            newPasswordTextBox.Location = new Point(80, 255);
            newPasswordTextBox.Name = "newPasswordTextBox";
            newPasswordTextBox.Size = new Size(340, 27);
            newPasswordTextBox.TabIndex = 5;
            newPasswordTextBox.UseSystemPasswordChar = true;
            //
            // confirmPasswordLabel
            //
            confirmPasswordLabel.AutoSize = true;
            confirmPasswordLabel.Font = new Font("Segoe UI", 10F);
            confirmPasswordLabel.ForeColor = Color.FromArgb(51, 51, 51);
            confirmPasswordLabel.Location = new Point(80, 300);
            confirmPasswordLabel.Name = "confirmPasswordLabel";
            confirmPasswordLabel.Size = new Size(160, 19);
            confirmPasswordLabel.TabIndex = 6;
            confirmPasswordLabel.Text = "Confirm New Password:";
            //
            // confirmPasswordTextBox
            //
            confirmPasswordTextBox.Font = new Font("Segoe UI", 11F);
            confirmPasswordTextBox.Location = new Point(80, 325);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.Size = new Size(340, 27);
            confirmPasswordTextBox.TabIndex = 7;
            confirmPasswordTextBox.UseSystemPasswordChar = true;
            //
            // changeBtn
            //
            changeBtn.Location = new Point(140, 380);
            changeBtn.Name = "changeBtn";
            changeBtn.Size = new Size(140, 30);
            changeBtn.TabIndex = 8;
            changeBtn.Text = "Change Password";
            changeBtn.UseVisualStyleBackColor = true;
            changeBtn.Click += changeBtn_Click;
            //
            // cancelBtn
            //
            cancelBtn.Location = new Point(290, 380);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(90, 30);
            cancelBtn.TabIndex = 9;
            cancelBtn.Text = "Cancel";
            cancelBtn.UseVisualStyleBackColor = true;
            cancelBtn.Click += cancelBtn_Click;
            //
            // ChangePasswordForm
            //
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(500, 450);
            Controls.Add(cancelBtn);
            Controls.Add(changeBtn);
            Controls.Add(confirmPasswordTextBox);
            Controls.Add(confirmPasswordLabel);
            Controls.Add(newPasswordTextBox);
            Controls.Add(newPasswordLabel);
            Controls.Add(currentPasswordTextBox);
            Controls.Add(currentPasswordLabel);
            Controls.Add(titleLabel);
            Controls.Add(iconBox);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChangePasswordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KeloGuard - Change Password";
            TopMost = true;
            ((System.ComponentModel.ISupportInitialize)iconBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox iconBox;
        private Label titleLabel;
        private Label currentPasswordLabel;
        private TextBox currentPasswordTextBox;
        private Label newPasswordLabel;
        private TextBox newPasswordTextBox;
        private Label confirmPasswordLabel;
        private TextBox confirmPasswordTextBox;
        private Button changeBtn;
        private Button cancelBtn;
    }
}
