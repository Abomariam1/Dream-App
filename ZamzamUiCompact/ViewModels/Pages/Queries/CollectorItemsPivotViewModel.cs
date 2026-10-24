using Microsoft.Win32;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Pivots;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;
public partial class CollectorItemsPivotViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    private const string collectorController = "CollectorVillage";
    const string employeeController = "Employee";

    [ObservableProperty()] DataTable _pivoteTable = new();
    [ObservableProperty] ObservableCollection<CollectorsItemsPivot> _pivots = [];

    [ObservableProperty] EmployeeLiteModel _collector = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _collectors = [];

    [ObservableProperty] ObservableCollection<CollectorStatisticModel> _collectorStatistic = [];

    [ObservableProperty] decimal _totalCollected;
    [ObservableProperty] int _itemsCount;

    [RelayCommand]
    public async Task GetCollectors()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallCollectors");
        Collectors = new ObservableCollection<EmployeeLiteModel>(result.Data.OrderBy(o => o.EmployeeName));
    }

    [RelayCommand]
    public async Task GetCollectorItemsPivot()
    {
        var result = await unitOfWork.Service<CollectorsItemsPivot>()
            .GetPivot($"{collectorController}/GetCollectorItemsPivot");
        if(result.Succeeded)
            Pivots = new ObservableCollection<CollectorsItemsPivot>(result.Data.OrderByDescending(o => o.TotalValue));
    }

    [RelayCommand]
    public async Task CollectorStatistics()
    {
        if(Collector is null || Collector.EmployeeId == 0) return;
        var result = await unitOfWork.Service<CollectorStatisticModel>().GetPivot($"{collectorController}/GetCollectorStatistics/{Collector.EmployeeId}");
        if(result.Succeeded)
        {
            CollectorStatistic = new ObservableCollection<CollectorStatisticModel>(result.Data.OrderByDescending(x => x.ItemsCount));
            TotalCollected = CollectorStatistic.Sum(x => x.Collected);
            ItemsCount = CollectorStatistic.Sum(x => x.ItemsCount);
        }
    }

    [RelayCommand]
    public async Task PrintTotals()
    {
        FileInfo file = GetFileInfo() ?? new(@"C:\سواقط.xlsx");

        await SaveExcelFile(Pivots, file);
    }

    [RelayCommand]
    public async Task PrintCollectorTotals()
    {
        FileInfo file = GetFileInfo() ?? new(@"C:\سواقط.xlsx");
        var dt = new DataTable();
        dt.Columns.Add("اسم المنطقة", typeof(string));
        dt.Columns.Add("عدد الاجهزة", typeof(int));
        dt.Columns.Add("اجمالى قيمة القسط", typeof(int));
        dt.Columns.Add("ما تم تحصيله", typeof(int));

        foreach(var item in CollectorStatistic)
            dt.Rows.Add
                (
                item.VillageName,
                item.ItemsCount,
                (int)item.ToBeCollecting,
                (int)item.Collected
                );

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"Statistics");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"احصائيات مناطق {Collector.EmployeeName}";
            worksheet.Cells["A1:D1"].Merge = true;
            worksheet.Cells["A1:D1"].Style.WrapText = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 18;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A2"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "Statistics");
            tbl.TableStyle = OfficeOpenXml.Table.TableStyles.Medium6;
            await package.SaveAsync();
        }
    }
    private async Task SaveExcelFile(ObservableCollection<CollectorsItemsPivot> delayedCustomerCollection, FileInfo file)
    {
        var dt = new DataTable();
        dt.Columns.Add("اسم المحصل", typeof(string));
        dt.Columns.Add("عدد الاجهزة", typeof(int));
        dt.Columns.Add("ما يجب تحصيله", typeof(int));
        dt.Columns.Add("ما تم تحصيله", typeof(int));

        foreach(var item in delayedCustomerCollection)
            dt.Rows.Add
                (
                item.CollectorName,
                item.ItemCount,
                (int)item.TotalValue,
                (int)item.TotalPayed
                );

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"Totals");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"تجميعة الاجهزة عند كل محصل";
            worksheet.Cells["A1:D1"].Merge = true;
            worksheet.Cells["A1:D1"].Style.WrapText = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 18;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A2"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "Totals");
            tbl.TableStyle = OfficeOpenXml.Table.TableStyles.Medium6;
            await package.SaveAsync();
        }
    }

    private static FileInfo? GetFileInfo()
    {
        SaveFileDialog saveFileDialog = new()
        {
            Filter = "Excel File(*.xlsx)|*.xlsx",
            Title = "Export to excel",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            OverwritePrompt = true
        };
        bool selected = saveFileDialog.ShowDialog() ?? false;
        if(!selected)
            return null;
        FileInfo file = new(saveFileDialog.FileName);
        return file;
    }

}
