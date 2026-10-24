using ZamzamUiCompact.Models.ReportsModel;

namespace ZamzamUiCompact.ViewModels.Pages.Reports;
public partial class InstallmentReportViewModel(ReportNotification notification): ObservableRecipient
{
    [ObservableProperty]
    IEnumerable<InstallmentReceiptModel> _installmentReceipts = [];

    protected override void OnActivated()
    {
        notification.ReportReceived -= OnReportReceived;
        notification.ReportReceived += OnReportReceived;

    }

    private void OnReportReceived(IEnumerable<InstallmentReceiptModel> enumerable)
    {
        InstallmentReceipts = enumerable;
        OnPropertyChanged(nameof(InstallmentReceipts));
    }

}
