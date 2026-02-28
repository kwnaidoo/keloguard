namespace KeloGuard
{
    partial class ViolationLogForm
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
            logListView = new ListView();
            timestampColumn = new ColumnHeader();
            typeColumn = new ColumnHeader();
            valueColumn = new ColumnHeader();
            browserColumn = new ColumnHeader();
            titleColumn = new ColumnHeader();
            countLabel = new Label();
            exportBtn = new Button();
            clearBtn = new Button();
            refreshBtn = new Button();
            closeBtn = new Button();
            SuspendLayout();
            // 
            // logListView
            // 
            logListView.Columns.AddRange(new ColumnHeader[] { timestampColumn, typeColumn, valueColumn, browserColumn, titleColumn });
            logListView.FullRowSelect = true;
            logListView.GridLines = true;
            logListView.Location = new Point(20, 20);
            logListView.Name = "logListView";
            logListView.Size = new Size(1960, 480);
            logListView.TabIndex = 0;
            logListView.UseCompatibleStateImageBehavior = false;
            logListView.View = View.Details;
            // 
            // timestampColumn
            // 
            timestampColumn.Text = "Date & Time";
            timestampColumn.Width = 180;
            // 
            // typeColumn
            // 
            typeColumn.Text = "Type";
            typeColumn.Width = 100;
            // 
            // valueColumn
            // 
            valueColumn.Text = "Blocked Content";
            valueColumn.Width = 400;
            // 
            // browserColumn
            // 
            browserColumn.Text = "Browser";
            browserColumn.Width = 150;
            // 
            // titleColumn
            // 
            titleColumn.Text = "Window Title";
            titleColumn.Width = 1120;
            // 
            // countLabel
            // 
            countLabel.AutoSize = true;
            countLabel.Font = new Font("Segoe UI", 10F);
            countLabel.ForeColor = Color.FromArgb(85, 85, 85);
            countLabel.Location = new Point(20, 515);
            countLabel.Name = "countLabel";
            countLabel.Size = new Size(251, 41);
            countLabel.TabIndex = 1;
            countLabel.Text = "Total Violations: 0";
            // 
            // exportBtn
            // 
            exportBtn.Location = new Point(1499, 510);
            exportBtn.Name = "exportBtn";
            exportBtn.Size = new Size(120, 46);
            exportBtn.TabIndex = 2;
            exportBtn.Text = "Export CSV";
            exportBtn.UseVisualStyleBackColor = true;
            exportBtn.Click += exportBtn_Click;
            // 
            // clearBtn
            // 
            clearBtn.Location = new Point(1638, 510);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(100, 46);
            clearBtn.TabIndex = 3;
            clearBtn.Text = "Clear Log";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // refreshBtn
            // 
            refreshBtn.Location = new Point(1757, 510);
            refreshBtn.Name = "refreshBtn";
            refreshBtn.Size = new Size(123, 46);
            refreshBtn.TabIndex = 4;
            refreshBtn.Text = "Refresh";
            refreshBtn.UseVisualStyleBackColor = true;
            refreshBtn.Click += refreshBtn_Click;
            // 
            // closeBtn
            // 
            closeBtn.Location = new Point(1886, 510);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new Size(94, 46);
            closeBtn.TabIndex = 5;
            closeBtn.Text = "Close";
            closeBtn.UseVisualStyleBackColor = true;
            closeBtn.Click += closeBtn_Click;
            // 
            // ViolationLogForm
            // 
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(2003, 601);
            Controls.Add(closeBtn);
            Controls.Add(refreshBtn);
            Controls.Add(clearBtn);
            Controls.Add(exportBtn);
            Controls.Add(countLabel);
            Controls.Add(logListView);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ViolationLogForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KeloGuard - Violation Log";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView logListView;
        private ColumnHeader timestampColumn;
        private ColumnHeader typeColumn;
        private ColumnHeader valueColumn;
        private ColumnHeader browserColumn;
        private ColumnHeader titleColumn;
        private Label countLabel;
        private Button exportBtn;
        private Button clearBtn;
        private Button refreshBtn;
        private Button closeBtn;
    }
}
