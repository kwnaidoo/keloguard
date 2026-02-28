using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace KeloGuard;

public partial class ViolationLogWindow : Window
{
    private readonly DatabaseService database;
    private readonly System.Drawing.Icon appIcon;

    public ViolationLogWindow(DatabaseService database, System.Drawing.Icon appIcon)
    {
        this.database = database;
        this.appIcon = appIcon;
        InitializeComponent();
        LoadIcon(appIcon);
        LoadLogs();
    }

    private void LoadIcon(System.Drawing.Icon appIcon)
    {
        try
        {
            if (System.IO.File.Exists("images/logo.ico"))
                Icon = new BitmapImage(new Uri(System.IO.Path.GetFullPath("images/logo.ico")));
        }
        catch { }
    }

    private void LoadLogs()
    {
        var logs = database.GetViolationLogs();
        LogDataGrid.ItemsSource = logs;
        CountLabel.Text = $"Total Violations: {logs.Count}";
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        LoadLogs();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        var result = System.Windows.MessageBox.Show(
            "Are you sure you want to clear all violation logs? This action cannot be undone.",
            "KeloGuard - Clear Logs",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (result == System.Windows.MessageBoxResult.Yes)
        {
            database.ClearViolationLogs();
            LoadLogs();
            System.Windows.MessageBox.Show("Violation logs have been cleared.", "KeloGuard", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        var logs = database.GetViolationLogs();
        if (logs.Count == 0)
        {
            System.Windows.MessageBox.Show("No violations to export.", "KeloGuard", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        var saveDialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv",
            DefaultExt = "csv",
            FileName = $"KeloGuard_ViolationLog_{DateTime.Now:yyyy-MM-dd_HHmmss}.csv"
        };

        if (saveDialog.ShowDialog() == true)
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

                System.Windows.MessageBox.Show(
                    $"Log exported successfully to:\n{saveDialog.FileName}",
                    "KeloGuard - Export Complete",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Failed to export log:\n{ex.Message}",
                    "KeloGuard - Export Error",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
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

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
