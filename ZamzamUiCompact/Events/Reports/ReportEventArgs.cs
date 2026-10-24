using ZamzamUiCompact.Models.ReportsModel;

namespace ZamzamUiCompact.Events.Reports;
public class ReportEventArgs(string reportFullPath, ObservableCollection<InstallmentReceiptModel> reportData): EventArgs
{
    public string ReportFullPath { get; } = reportFullPath;
    public ObservableCollection<InstallmentReceiptModel> ReportData { get; } = reportData;

    public event EventHandler<ReportEventArgs>? SendReport;
    public void OnSendReport(ReportEventArgs e)
    {
        SendReport?.Invoke(this, e);
    }

}
