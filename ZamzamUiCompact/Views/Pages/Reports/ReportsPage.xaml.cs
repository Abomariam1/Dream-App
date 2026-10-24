using Microsoft.Reporting.WinForms;
using System.ComponentModel;
using ZamzamUiCompact.ViewModels.Pages.Reports;
namespace ZamzamUiCompact.Views.Pages.Reports;
/// <summary>
/// Interaction logic for ReportsPage.xaml
/// </summary>
public partial class ReportsPage : INavigableView<InstallmentReportViewModel>
{
    public InstallmentReportViewModel ViewModel { get; }
    public ReportsPage(InstallmentReportViewModel viewModel)
    {
        ViewModel = viewModel;
        ViewModel.IsActive = true;
        DataContext = this;

        ViewModel.PropertyChanged += OnPropertyChanged;
        InitializeComponent();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if(e.PropertyName == nameof(ViewModel.InstallmentReceipts))
        {
            //"ZamzamUiCompact.Reports.RDLCs.InstallmentReceiptReport.rdlc"
            //string appPath = Path.Combine(Assembly.GetExecutingAssembly().Location, "Reports\\RDLCs\\InstallmentReceiptReport.rdlc");
            //string appPath = Path.Combine(Assembly.GetEntryAssembly().Location, "Reports.RDLCs.InstallmentReceiptReport.rdlc");
            string appPath = "ZamzamUiCompact.Reports.RDLCs.InstallmentReceiptReport.rdlc";
            reportViewer.LocalReport.ReportEmbeddedResource = appPath;

            // Update the report data source with the new data"E:\Work\Projects\ZamzamUiCompact\Reports\RDLCs\InstallmentReceiptReport.rdlc"
            var dataSource = new ReportDataSource("InstallmentDataSet")
            {
                Value = ViewModel.InstallmentReceipts
            };
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(dataSource);
            reportViewer.RefreshReport();
        }

    }

}
