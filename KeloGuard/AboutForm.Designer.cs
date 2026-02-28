namespace KeloGuard
{
    partial class AboutForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            headerPanel = new Panel();
            titleLabel = new Label();
            iconBox = new PictureBox();
            descLabel = new Label();
            authorLabel = new Label();
            linkLabel = new LinkLabel();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconBox).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(250, 250, 250);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(iconBox);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(6, 7, 6, 7);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1123, 173);
            headerPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(32, 32, 32);
            titleLabel.Location = new Point(150, 44);
            titleLabel.Margin = new Padding(6, 0, 6, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(900, 86);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "KeloGuard";
            // 
            // iconBox
            // 
            iconBox.Location = new Point(43, 37);
            iconBox.Margin = new Padding(6, 7, 6, 7);
            iconBox.Name = "iconBox";
            iconBox.Size = new Size(86, 99);
            iconBox.SizeMode = PictureBoxSizeMode.StretchImage;
            iconBox.TabIndex = 0;
            iconBox.TabStop = false;
            // 
            // descLabel
            // 
            descLabel.Font = new Font("Segoe UI", 9.5F);
            descLabel.ForeColor = Color.FromArgb(80, 80, 80);
            descLabel.Location = new Point(64, 234);
            descLabel.Margin = new Padding(6, 0, 6, 0);
            descLabel.Name = "descLabel";
            descLabel.Size = new Size(1007, 222);
            descLabel.TabIndex = 1;
            descLabel.Text = resources.GetString("descLabel.Text");
            descLabel.Click += descLabel_Click;
            // 
            // authorLabel
            // 
            authorLabel.Font = new Font("Segoe UI", 9F);
            authorLabel.ForeColor = Color.FromArgb(100, 100, 100);
            authorLabel.Location = new Point(64, 481);
            authorLabel.Margin = new Padding(6, 0, 6, 0);
            authorLabel.Name = "authorLabel";
            authorLabel.Size = new Size(1007, 148);
            authorLabel.TabIndex = 2;
            authorLabel.Text = "Built by Kevin Naidoo, an experienced programmer with over 15 years of software development expertise.";
            // 
            // linkLabel
            // 
            linkLabel.Font = new Font("Segoe UI", 9.5F);
            linkLabel.LinkColor = Color.FromArgb(0, 120, 212);
            linkLabel.Location = new Point(64, 654);
            linkLabel.Margin = new Padding(6, 0, 6, 0);
            linkLabel.Name = "linkLabel";
            linkLabel.Size = new Size(750, 148);
            linkLabel.TabIndex = 3;
            linkLabel.TabStop = true;
            linkLabel.Text = "Visit kevincoder.co.za";
            linkLabel.LinkClicked += linkLabel_LinkClicked;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1123, 890);
            Controls.Add(linkLabel);
            Controls.Add(authorLabel);
            Controls.Add(descLabel);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(6, 7, 6, 7);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "About KeloGuard";
            TopMost = true;
            headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconBox).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.PictureBox iconBox;
        private System.Windows.Forms.Label descLabel;
        private System.Windows.Forms.Label authorLabel;
        private System.Windows.Forms.LinkLabel linkLabel;
    }
}
