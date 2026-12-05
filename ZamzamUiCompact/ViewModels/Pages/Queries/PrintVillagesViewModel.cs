using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Queries;
using ZamzamUiCompact.Models.ReportsModel;
using ZamzamUiCompact.ViewModels.Pages.Reports;
using ZamzamUiCompact.Views.Pages.Reports;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class PrintVillagesViewModel(IUnitOfWork unitOfWork, INavigationService navigationService, ReportNotification notification) : BaseValidator
{
    const string employeeController = "Employee";
    const string villagController = "Village";
    const string collectorVillageController = "CollectorVillage";


    [ObservableProperty] EmployeeLiteModel _Collector = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _collectors = [];

    [ObservableProperty] VillageLiteModel _collectorVillage = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _collectorVillageList = [];

    [ObservableProperty] VillageLiteModel _printVillage = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _printVillages = [];

    [ObservableProperty] ObservableCollection<PrintVillagesModel> _custmersList = [];
    [ObservableProperty] List<InstallmentReceiptModel> _installmentReceiptModels = [];

    [RelayCommand]
    public async Task StartUp()
    {
        await GetCollectors();
    }

    [RelayCommand]
    public async Task GetCollectors()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallCollectors");
        Collectors = [.. result.Data.OrderBy(o => o.EmployeeName)];
    }

    [RelayCommand]
    public async Task GetVillagesByCollector()
    {
        Result<List<CollectorVillageResponseModel>>? villages = await unitOfWork.Service<CollectorVillageResponseModel>()
            .GetAllAsync($"{collectorVillageController}/getbyCollector/{Collector.EmployeeId}");

        if(villages.Succeeded)
        {
            CollectorVillageList.Clear();
            List<CollectorVillageResponseModel>? list = [.. villages.Data.OrderBy(v => v.VillageName)];
            list.ForEach(x =>
            {
                CollectorVillageList.Add(new VillageLiteModel
                {
                    VillageId = x.VillageId,
                    VillageName = x.VillageName,
                });
            });
        } else
            Validate(villages.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public void AddToPrintList()
    {
        if(CollectorVillage is null || CollectorVillage.VillageId == Guid.Empty)
            return;
        if(PrintVillages.Any(x => x.VillageId == CollectorVillage.VillageId))
            return;
        PrintVillages.Add(CollectorVillage);
    }


    [RelayCommand]
    public void AddAllToPrintList()
    {
        if(CollectorVillageList.Count == 0) return;
        foreach(var village in CollectorVillageList)
        {
            if(PrintVillages.Any(x => x.VillageId == village.VillageId))
                continue;
            PrintVillages.Add(village);
        }
    }


    [RelayCommand]
    public void RemoveFromPrintList()
    {

        if(PrintVillage is not null || PrintVillage.CityId != Guid.Empty)
            PrintVillages.Remove(PrintVillage);
    }
    [RelayCommand]
    public void RemoveAllFromPrintList()
    {
        if(PrintVillage is null || PrintVillage.VillageId == Guid.Empty)
            return;
        PrintVillages.Clear();
    }

    [RelayCommand]
    public async Task GetCustomers()
    {
        if(PrintVillages.Count == 0) return;
        List<Guid> villages = [];
        foreach(var village in PrintVillages)
        {
            villages.Add(village.VillageId);
        }
        var result = await unitOfWork.Service<PrintVillagesModel>()
            .GetListOfObject($"{collectorVillageController}/printVillages", villages);
        CustmersList.Clear();
        CustmersList = [.. result?.Data ?? []];
    }

    [RelayCommand]
    public async Task PrintToExcel()
    {
        var file = GetFileInfo();
        using(var package = new ExcelPackage(file))
        {
            var month = DateTime.Now.Date.Month;
            var worksheet = package.Workbook.Worksheets.Add("طباعة");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"طباعة مناطق";
            worksheet.Cells["A1:C1"].Merge = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 24;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            DataTable dt = new();
            dt.Columns.Add("اسم العميل", typeof(string));
            dt.Columns.Add("التليفون", typeof(string));
            dt.Columns.Add("العنوان", typeof(string));
            dt.Columns.Add("ملاحظات", typeof(string));
            dt.Columns.Add("المنطقة", typeof(string));
            dt.Columns.Add("الباقي", typeof(int));
            dt.Columns.Add("قيمة القسط", typeof(int));
            dt.Columns.Add("اخر عملية دفع", typeof(DateTime));
            foreach(var cust in CustmersList)
            {
                var newRow = dt.NewRow();
                newRow["اسم العميل"] = cust.CustomerName;
                newRow["التليفون"] = cust.Phone;
                newRow["العنوان"] = cust.Address;
                newRow["ملاحظات"] = cust.Notes;
                newRow["المنطقة"] = cust.City;
                newRow["الباقي"] = cust.Remain;
                newRow["قيمة القسط"] = cust.InstallmentValue;
                newRow["اخر عملية دفع"] = cust.LastPayed;
                dt.Rows.Add(newRow);
            }
            var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "newTable");
            tbl.Columns["اخر عملية دفع"].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            await package.SaveAsync();
        }

    }

    [RelayCommand]
    public async Task PrintRecipt()
    {
        var currentDate = DateTime.Now;
        currentDate = currentDate.Day > 20 ? currentDate.AddMonths(1) : currentDate;
        InstallmentReceiptModels.Clear();
        foreach(var item in CustmersList)
        {
            var newRow = new InstallmentReceiptModel
            {
                CustomerId = item.CustomerId.ToString(),
                CustomerName = item.CustomerName,
                Phone = item.Phone,
                Date = currentDate.ToString("MMMM/yyyy"),
                Address = $"{item.City},{item.Address}",
                Value = (item.InstallmentValue < item.Remain ? item.InstallmentValue : item.Remain).ToString("###"),
                Remain = ((int)item.Remain - item.InstallmentValue) < 0 ? 0.ToString() :
                ((int)item.Remain - item.InstallmentValue).ToString("#####"),
                Items = currentDate.ToString("MMMM", CultureInfo.CurrentCulture),
                ProductName = item.ProductName,
                Payed = item.Payed.ToString(),
                Count = item.Count.ToString()
            };
            InstallmentReceiptModels.Add(newRow); // Ensure InstallmentReceiptModels is a List<InstallmentReceiptModel>
            _ = navigationService.Navigate(typeof(ReportsPage));
        }

        notification.OnReportReceived(InstallmentReceiptModels); // Pass the correct data type
        await Task.CompletedTask;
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
