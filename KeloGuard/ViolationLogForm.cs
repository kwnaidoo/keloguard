namespace KeloGuard;

public partial class ViolationLogForm : Form
{
    private readonly DatabaseService database;
    private readonly Icon appIcon;

    public ViolationLogForm(DatabaseService database, Icon appIcon)
    {
        this.database = database;
        this.appIcon = appIcon;
        InitializeComponent();
        LoadLogs();
    }

    private void LoadLogs()
    {
        logListView.Items.Clear();
        var logs = database.GetViolationLogs();

        foreach (var log in logs)
        {
            var item = new ListViewItem(log.Timestamp);
            item.SubItems.Add(log.TriggerType);
            item.SubItems.Add(log.TriggerValue);
            item.SubItems.Add(log.BrowserName);
            item.SubItems.Add(log.WindowTitle);
            logListView.Items.Add(item);
        }

        countLabel.Text = $"Total Violations: {logs.Count}";
    }

    private void clearBtn_Click(object sender, EventArgs e)
    {
        var result = MessageBox.Show(
            "Are you sure you want to clear all violation logs? This action cannot be undone.",
            "KeloGuard - Clear Logs",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            database.ClearViolationLogs();
            LoadLogs();
            MessageBox.Show("Violation logs have been cleared.", "KeloGuard", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void closeBtn_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void refreshBtn_Click(object sender, EventArgs e)
    {
        LoadLogs();
    }

    private void exportBtn_Click(object sender, EventArgs e)
    {
        var logs = database.GetViolationLogs();
        if (logs.Count == 0)
        {
            MessageBox.Show("No violations to export.", "KeloGuard", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv",
            DefaultExt = "csv",
            FileName = $"KeloGuard_ViolationLog_{DateTime.Now:yyyy-MM-dd_HHmmss}.csv"
        };

        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                using var writer = new StreamWriter(saveDialog.FileName);

                // Write header
                writer.WriteLine("Date & Time,Type,Blocked Content,Browser,Window Title");

                // Write data
                foreach (var log in logs)
                {
                    var timestamp = EscapeCsvField(log.Timestamp);
                    var type = EscapeCsvField(log.TriggerType);
                    var value = EscapeCsvField(log.TriggerValue);
                    var browser = EscapeCsvField(log.BrowserName);
                    var title = EscapeCsvField(log.WindowTitle);

                    writer.WriteLine($"{timestamp},{type},{value},{browser},{title}");
                }

                MessageBox.Show(
                    $"Log exported successfully to:\n{saveDialog.FileName}",
                    "KeloGuard - Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to export log:\n{ex.Message}",
                    "KeloGuard - Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    private static string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return "";

        // If field contains comma, quote, or newline, wrap in quotes and escape quotes
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }

        return field;
    }
}
