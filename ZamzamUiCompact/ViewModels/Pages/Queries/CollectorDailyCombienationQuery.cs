using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class CollectorDailyCombienationQueryViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    private const string daileyCollector = "Installment/GetDailyCombien";
    private const string monthlyCollector = "Installment/GetMonthlyCombien";
    [ObservableProperty] ObservableCollection<DailyCombiendModel> _monthlycombiendModels = [];
    [ObservableProperty] ObservableCollection<DailyCombiendModel> _dailycombiendModels = [];
    [ObservableProperty] decimal _dailyTotal;
    [ObservableProperty] decimal _MonthlyTotal;
    [ObservableProperty] DateTime _collectingDateFrom = DateTime.Now;
    [ObservableProperty] DateTime _collectingDateTo = DateTime.Now;
    [ObservableProperty] DateTime _collectingDate = DateTime.Now;

    [RelayCommand]
    public async Task GetCombienation()
    {
        Result<List<DailyCombiendModel>>? monthly = await unitOfWork.Service<DailyCombiendModel>().GetAllAsync(monthlyCollector);
        if(monthly.Succeeded)
        {
            MonthlycombiendModels.Clear();
            MonthlycombiendModels = new ObservableCollection<DailyCombiendModel>(monthly.Data.OrderBy(c => c.Total));
            MonthlyTotal = MonthlycombiendModels.Sum(c => c.Total);
        }
    }

    [RelayCommand]
    public async Task PrintCombienationAsync()
    {

        FileInfo file = GetFileInfo() ?? new(@"C:\سواقط.xlsx");
        var dt = new DataTable();
        dt.Columns.Add("اسم المحصل");
        dt.Columns.Add("اجمالى التحصيل");

        foreach(var item in MonthlycombiendModels)
            dt.Rows.Add
                (
                item.CollectorName,
                item.Total
                );

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"Totals");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"اجمالى التحصيل لشهر {DateTime.Now:MMMM}";
            worksheet.Cells["A1:D3"].Merge = true;
            worksheet.Cells["A1:D3"].Style.WrapText = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 18;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "CollectorStatistics");
            await package.SaveAsync();
        }


    }

    [RelayCommand]
    public async Task PrintDailyCombienationAsync()
    {

        FileInfo file = GetFileInfo() ?? new(@"C:\سواقط.xlsx");
        var dt = new DataTable();
        dt.Columns.Add("اسم المحصل");
        dt.Columns.Add("اجمالى التحصيل");

        foreach(var item in DailycombiendModels)
            dt.Rows.Add
                (
                item.CollectorName,
                item.Total
                );

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"Totals");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"اجمالى التحصيل يوم {CollectingDate.Date:d}";
            worksheet.Cells["A1:D3"].Merge = true;
            worksheet.Cells["A1:D3"].Style.WrapText = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 18;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "CollectorStatistics");
            await package.SaveAsync();
        }


    }

    [RelayCommand]
    public async Task GetDailyCombien()
    {
        Result<List<DailyCombiendModel>>? daily = await unitOfWork.Service<DailyCombiendModel>().GetListOfObject($"Installment/GetDailyCombien", new { From = CollectingDateFrom.Date, To = CollectingDateTo.Date });
        if(daily.Succeeded)
        {
            DailycombiendModels.Clear();
            DailycombiendModels = new ObservableCollection<DailyCombiendModel>(daily.Data.OrderBy(c => c.Total));
            DailyTotal = DailycombiendModels.Sum(c => c.Total);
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

