using ZamzamUiCompact.Models.ReportsModel;

namespace ZamzamUiCompact.ViewModels.Pages.Reports;
public class ReportNotification
{
    public event Action<IEnumerable<InstallmentReceiptModel>>? ReportReceived;
    public void OnReportReceived(IEnumerable<InstallmentReceiptModel> report)
    {
        ReportReceived?.Invoke(report);
    }

}
