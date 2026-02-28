namespace KeloGuard
{
    partial class PasswordSetupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            iconBox = new PictureBox();
            titleLabel = new Label();
            instructionLabel = new Label();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            confirmLabel = new Label();
            confirmTextBox = new TextBox();
            createBtn = new Button();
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
            titleLabel.Location = new Point(0, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(100, 23);
            titleLabel.TabIndex = 1;
            // 
            // instructionLabel
            // 
            instructionLabel.Location = new Point(0, 0);
            instructionLabel.Name = "instructionLabel";
            instructionLabel.Size = new Size(100, 23);
            instructionLabel.TabIndex = 2;
            // 
            // passwordLabel
            // 
            passwordLabel.Location = new Point(0, 0);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(100, 23);
            passwordLabel.TabIndex = 3;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(0, 0);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(100, 43);
            passwordTextBox.TabIndex = 4;
            // 
            // confirmLabel
            // 
            confirmLabel.Location = new Point(0, 0);
            confirmLabel.Name = "confirmLabel";
            confirmLabel.Size = new Size(100, 23);
            confirmLabel.TabIndex = 5;
            // 
            // confirmTextBox
            // 
            confirmTextBox.Location = new Point(0, 0);
            confirmTextBox.Name = "confirmTextBox";
            confirmTextBox.Size = new Size(100, 43);
            confirmTextBox.TabIndex = 6;
            // 
            // createBtn
            // 
            createBtn.FlatAppearance.BorderSize = 0;
            createBtn.Location = new Point(0, 0);
            createBtn.Name = "createBtn";
            createBtn.Size = new Size(75, 23);
            createBtn.TabIndex = 7;
            createBtn.Click += CreateBtn_Click;
            // 
            // PasswordSetupForm
            // 
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(717, 646);
            Controls.Add(iconBox);
            Controls.Add(titleLabel);
            Controls.Add(instructionLabel);
            Controls.Add(passwordLabel);
            Controls.Add(passwordTextBox);
            Controls.Add(confirmLabel);
            Controls.Add(confirmTextBox);
            Controls.Add(createBtn);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PasswordSetupForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KeloGuard - First Time Setup";
            Load += PasswordSetupForm_Load;
            ((System.ComponentModel.ISupportInitialize)iconBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label instructionLabel;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private Label confirmLabel;
        private TextBox confirmTextBox;
        private Button createBtn;
        private PictureBox iconBox;
    }
}
