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
            exitBtn = new PrimaryButton();
            exitAndDisableBtn = new SecondaryButton();
            aboutBtn = new SecondaryButton();
            closeBtn = new SecondaryButton();
            exitToolTip = new ToolTip(components);
            disableToolTip = new ToolTip(components);
            SuspendLayout();
            // 
            // statusLabel
            // 
            statusLabel.Font = new Font("Segoe UI", 10F);
            statusLabel.ForeColor = Color.FromArgb(80, 80, 80);
            statusLabel.Location = new Point(64, 123);
            statusLabel.Margin = new Padding(6, 0, 6, 0);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(836, 123);
            statusLabel.TabIndex = 0;
            statusLabel.Text = "KeloGuard is actively protecting your system";
            statusLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // exitBtn
            // 
            exitBtn.BackColor = Color.Transparent;
            exitBtn.FlatStyle = FlatStyle.Flat;
            exitBtn.Font = new Font("Segoe UI", 9.5F);
            exitBtn.Location = new Point(64, 358);
            exitBtn.Margin = new Padding(6, 7, 6, 7);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(836, 109);
            exitBtn.TabIndex = 1;
            exitBtn.Text = "Exit App";
            exitToolTip.SetToolTip(exitBtn, "Close the app (protection remains active)");
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // exitAndDisableBtn
            // 
            exitAndDisableBtn.BackColor = Color.Transparent;
            exitAndDisableBtn.FlatStyle = FlatStyle.Flat;
            exitAndDisableBtn.Font = new Font("Segoe UI", 9.5F);
            exitAndDisableBtn.Location = new Point(64, 491);
            exitAndDisableBtn.Margin = new Padding(6, 7, 6, 7);
            exitAndDisableBtn.Name = "exitAndDisableBtn";
            exitAndDisableBtn.Size = new Size(836, 109);
            exitAndDisableBtn.TabIndex = 2;
            exitAndDisableBtn.Text = "Exit App and Disable";
            disableToolTip.SetToolTip(exitAndDisableBtn, "Close and remove website blocks");
            exitAndDisableBtn.UseVisualStyleBackColor = false;
            exitAndDisableBtn.Click += exitAndDisableBtn_Click;
            // 
            // aboutBtn
            // 
            aboutBtn.BackColor = Color.Transparent;
            aboutBtn.FlatStyle = FlatStyle.Flat;
            aboutBtn.Font = new Font("Segoe UI", 9.5F);
            aboutBtn.Location = new Point(64, 649);
            aboutBtn.Margin = new Padding(6, 7, 6, 7);
            aboutBtn.Name = "aboutBtn";
            aboutBtn.Size = new Size(396, 104);
            aboutBtn.TabIndex = 3;
            aboutBtn.Text = "About";
            aboutBtn.UseVisualStyleBackColor = false;
            aboutBtn.Click += aboutBtn_Click;
            // 
            // closeBtn
            // 
            closeBtn.BackColor = Color.Transparent;
            closeBtn.FlatStyle = FlatStyle.Flat;
            closeBtn.Font = new Font("Segoe UI", 9.5F);
            closeBtn.Location = new Point(504, 649);
            closeBtn.Margin = new Padding(6, 7, 6, 7);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new Size(396, 104);
            closeBtn.TabIndex = 4;
            closeBtn.Text = "Close";
            closeBtn.UseVisualStyleBackColor = false;
            closeBtn.Click += closeBtn_Click;
            // 
            // ControlPanelForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(951, 841);
            Controls.Add(closeBtn);
            Controls.Add(aboutBtn);
            Controls.Add(exitAndDisableBtn);
            Controls.Add(exitBtn);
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
        private KeloGuard.PrimaryButton exitBtn;
        private KeloGuard.SecondaryButton exitAndDisableBtn;
        private KeloGuard.SecondaryButton aboutBtn;
        private KeloGuard.SecondaryButton closeBtn;
        private System.Windows.Forms.ToolTip exitToolTip;
        private System.Windows.Forms.ToolTip disableToolTip;
    }
}
