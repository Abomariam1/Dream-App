using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class InstallmentCustomerDelayQueryViewModel(IUnitOfWork unitOfWork, ISnackbarService snackbarService) : BaseValidator
{
    const string employeeController = "Employee";
    const string installmentController = "Installment";

    [ObservableProperty] EmployeeLiteModel _employee = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _employees = [];
    [ObservableProperty] InstallmentCollectorDelayModel _delayedCustomer = new();
    [ObservableProperty] ObservableCollection<InstallmentCollectorDelayModel> _delayedCustomerCollection = [];
    [ObservableProperty] decimal _TotalDelayed;

    [RelayCommand]
    public async Task StartUp()
    {
        await GetEmployees();
    }

    [RelayCommand]
    public async Task GetDelayedCustomers()
    {
        if(Employee is null || Employee.EmployeeId == Guid.Empty) return;
        var list = await unitOfWork.Service<InstallmentCollectorDelayModel>()
            .GetAllAsync($"{installmentController}/GetDelayedCustomers/{Employee.EmployeeId}");
        if(list.Succeeded)
        {
            DelayedCustomerCollection = [.. list.Data.OrderBy(x => x.VillageId)];
            TotalDelayed = list.Data.Sum(x => x.InstalmentValue - x.Payed);
        }
    }

    [RelayCommand]
    public async Task GetEmployees()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>()
            .GetAllAsync($"{employeeController}/getallLite");
        if(result.Succeeded)
        {
            Employees = new ObservableCollection<EmployeeLiteModel>(result.Data.Where(x => x.DepartmentId == Guid.Parse("01A18DBB-9326-789E-A6AE-ECDE36203EFE")));
        } else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task Print()
    {
        FileInfo file = GetFileInfo() ?? new(@"C:\سواقط.xlsx");

        await SaveExcelFile(DelayedCustomerCollection, file);
    }

    private async Task SaveExcelFile(ObservableCollection<InstallmentCollectorDelayModel> delayedCustomerCollection, FileInfo file)
    {
        var dt = new DataTable();
        dt.Columns.Add("اسم العميل");
        dt.Columns.Add("التليفون");
        dt.Columns.Add("العنوان");
        dt.Columns.Add("الرصيد", typeof(int));
        dt.Columns.Add("قيمة القسط", typeof(int));
        dt.Columns.Add("المدفوع", typeof(int));
        dt.Columns.Add("اخر عملية دفع", typeof(DateTime));
        dt.Columns.Add("المنطقة");

        foreach(var item in delayedCustomerCollection)
            dt.Rows.Add(
                item.CustomerName,
                item.Phone,
                item.Address,
                (int)item.Balance,
                (int)item.InstalmentValue,
                (int)item.Payed,
                item.LastPayment.Date,
                item.VillageName);

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"سواقط {Employee.EmployeeName}");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"سواقط {Employee.EmployeeName}";
            worksheet.Cells["A1:C1"].Merge = true;
            //worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 24;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "delayed");
            tbl.Columns["اخر عملية دفع"].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            tbl.Columns["المدفوع"].DataStyle.NumberFormat.Format = "0";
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

    private void ShowSnackbar()
    {
        InfoBarTitle = "TestSnackBar";
        Message = "I'm happy to test snackbar";
        SnackbarAppearance = ControlAppearance.Success;

        OnOpenSnackbar();
    }


    private void OnOpenSnackbar()
    {
        snackbarService.Show(InfoBarTitle,
            Message,
SnackbarAppearance,
            new SymbolIcon(SymbolRegular.Fluent24),
            TimeSpan.FromSeconds(SnackbarTimeout)
        );
    }


}

