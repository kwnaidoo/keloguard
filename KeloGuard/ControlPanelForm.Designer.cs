namespace KeloGuard
{
    partial class ControlPanelForm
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            statusLabel = new Label();
            viewLogBtn = new Button();
            changePasswordBtn = new Button();
            stopProtectionBtn = new Button();
            aboutBtn = new Button();
            closeBtn = new Button();
            SuspendLayout();
            // 
            // statusLabel
            //
            statusLabel.Font = new Font("Segoe UI", 10F);
            statusLabel.ForeColor = Color.FromArgb(80, 80, 80);
            statusLabel.Location = new Point(64, 60);
            statusLabel.Margin = new Padding(6, 0, 6, 0);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(836, 80);
            statusLabel.TabIndex = 0;
            statusLabel.Text = "KeloGuard is actively protecting your system";
            statusLabel.TextAlign = ContentAlignment.TopCenter;
            //
            // viewLogBtn
            //
            viewLogBtn.Location = new Point(64, 170);
            viewLogBtn.Margin = new Padding(6, 7, 6, 7);
            viewLogBtn.Name = "viewLogBtn";
            viewLogBtn.Size = new Size(836, 50);
            viewLogBtn.TabIndex = 1;
            viewLogBtn.Text = "View Block Log";
            viewLogBtn.UseVisualStyleBackColor = true;
            viewLogBtn.Click += viewLogBtn_Click;
            //
            // changePasswordBtn
            //
            changePasswordBtn.Location = new Point(64, 240);
            changePasswordBtn.Margin = new Padding(6, 7, 6, 7);
            changePasswordBtn.Name = "changePasswordBtn";
            changePasswordBtn.Size = new Size(836, 50);
            changePasswordBtn.TabIndex = 2;
            changePasswordBtn.Text = "Change Password";
            changePasswordBtn.UseVisualStyleBackColor = true;
            changePasswordBtn.Click += changePasswordBtn_Click;
            //
            // stopProtectionBtn
            //
            stopProtectionBtn.Location = new Point(64, 310);
            stopProtectionBtn.Margin = new Padding(6, 7, 6, 7);
            stopProtectionBtn.Name = "stopProtectionBtn";
            stopProtectionBtn.Size = new Size(836, 50);
            stopProtectionBtn.TabIndex = 3;
            stopProtectionBtn.Text = "Stop Protection and Exit";
            stopProtectionBtn.UseVisualStyleBackColor = true;
            stopProtectionBtn.Click += stopProtectionBtn_Click;
            //
            // aboutBtn
            //
            aboutBtn.Location = new Point(64, 380);
            aboutBtn.Margin = new Padding(6, 7, 6, 7);
            aboutBtn.Name = "aboutBtn";
            aboutBtn.Size = new Size(396, 50);
            aboutBtn.TabIndex = 4;
            aboutBtn.Text = "About";
            aboutBtn.UseVisualStyleBackColor = true;
            aboutBtn.Click += aboutBtn_Click;
            //
            // closeBtn
            //
            closeBtn.Location = new Point(504, 380);
            closeBtn.Margin = new Padding(6, 7, 6, 7);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new Size(396, 50);
            closeBtn.TabIndex = 5;
            closeBtn.Text = "Close";
            closeBtn.UseVisualStyleBackColor = true;
            closeBtn.Click += closeBtn_Click;
            // 
            // ControlPanelForm
            //
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(951, 480);
            Controls.Add(closeBtn);
            Controls.Add(aboutBtn);
            Controls.Add(stopProtectionBtn);
            Controls.Add(changePasswordBtn);
            Controls.Add(viewLogBtn);
            Controls.Add(statusLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(6, 7, 6, 7);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ControlPanelForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KeloGuard - Control Panel";
            TopMost = true;
            Load += ControlPanelForm_Load;
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label statusLabel;
        private Button viewLogBtn;
        private Button changePasswordBtn;
        private Button stopProtectionBtn;
        private Button aboutBtn;
        private Button closeBtn;
    }
}
