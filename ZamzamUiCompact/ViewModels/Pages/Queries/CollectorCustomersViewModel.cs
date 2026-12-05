using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class CollectorCustomersViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    private readonly string CustomerController = "Customer";
    private readonly string employeeController = "Employee";

    [ObservableProperty] EmployeeLiteModel _employee = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _employees = [];

    [ObservableProperty] CollectorCustomerModel _customer = new();
    [ObservableProperty] ObservableCollection<CollectorCustomerModel> _customers = [];

    [ObservableProperty] int _customerCount;
    [ObservableProperty] int _ItemsCount;
    [RelayCommand]
    public async Task StartUp()
    {
        await GetEmployees();
    }

    [RelayCommand]
    public async Task GetCollectorCustomers()
    {
        if(Employee is null || Employee.EmployeeId == Guid.Empty)
        {
            Validate("برجاء اختيار المحصل اولا...", "Error", InfoBarSeverity.Error);
            return;
        }
        Result<List<CollectorCustomerModel>>? result = await unitOfWork.Service<CollectorCustomerModel>()
            .GetAllAsync($"{CustomerController}/CollectorCustomers/{Employee.EmployeeId}");
        if(result.Succeeded)
        {
            Customers = [.. result.Data.OrderBy(x => x.VillageName)
                .ThenBy(x => x.CustomerName)];
            CustomerCount = result.Data.Count;
            ItemsCount = result.Data.Sum(x => x.ProductsCount);
        } else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }
    private async Task GetEmployees()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>()
            .GetAllAsync($"{employeeController}/getallCollectors");
        if(result.Succeeded)
        {
            Employees = new ObservableCollection<EmployeeLiteModel>(result.Data);
        } else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task Print()
    {
        FileInfo file = GetFileInfo() ?? new(@"C:\بيانات المحصلين.xlsx");

        await SaveExcelFile(Customers, file);
    }

    private async Task SaveExcelFile(ObservableCollection<CollectorCustomerModel> collectorCustomers, FileInfo file)
    {
        var dt = new DataTable();
        dt.Columns.Add("رقم العميل", typeof(int));
        dt.Columns.Add("اسم العميل", typeof(string));
        dt.Columns.Add("التليفون", typeof(string));
        dt.Columns.Add("العنوان", typeof(string));
        dt.Columns.Add("ملاحظات", typeof(string));
        dt.Columns.Add("عدد", typeof(int));
        dt.Columns.Add("اسم الجهاز", typeof(string));
        dt.Columns.Add("الرصيد", typeof(int));
        dt.Columns.Add("المدفوع", typeof(int));
        dt.Columns.Add("اخر عملية دفع", typeof(DateTime));
        dt.Columns.Add("المنطقة");

        foreach(var item in collectorCustomers)
            dt.Rows.Add(
                item.CustomerId,
                item.CustomerName,
                item.CustomerPhone,
                item.CustomerAddress,
                item.Notes,
                item.ProductsCount,
                item.ProductName,
                (int)item.Balance,
                (int)item.TotalPayed,
                item.LastPayment.ToString("dd-MM-yyyy"),
                item.VillageName);

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"عملاء محصل {Employee.EmployeeName}");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"العملاء لدي المحصل {Employee.EmployeeName}";
            worksheet.Cells["A1:C1"].Merge = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 24;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A2"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "CollectorCustomers");
            tbl.Columns["اخر عملية دفع"].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            //tbl.Columns[4].DataStyle.NumberFormat.Format = "0";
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
