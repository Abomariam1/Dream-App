using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;
public partial class InstallmentQueryViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    const string employeeController = "Employee";
    const string installmentController = "Installment";
    [ObservableProperty] bool _isTwoDatesChecked;
    [ObservableProperty] bool _isCollectorTwoDatesChecked;
    [ObservableProperty] bool _isTodayChecked;
    [ObservableProperty] DateTime _fromDate = DateTime.Now;
    [ObservableProperty] DateTime _toDate = DateTime.Now;

    [ObservableProperty] InstallmentModel _installment = new();
    [ObservableProperty] ObservableCollection<InstallmentModel> _installments = [];

    [ObservableProperty] EmployeeLiteModel _employee = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _employees = [];
    [ObservableProperty] decimal _amount;
    [ObservableProperty] bool _isCollectorEnable;
    [ObservableProperty] bool _isFromDateEnable;
    [ObservableProperty] bool _isToDateEnable;


    [RelayCommand]
    public async Task StartUp()
    {
        await GetEmployees();
    }

    [RelayCommand]
    public async Task Show()
    {
        bool isTowDay = IsTodayChecked;
        bool isTow = IsTwoDatesChecked;
        bool iscoll = IsCollectorTwoDatesChecked;

        if(IsCollectorTwoDatesChecked)
        {
            var obj = new { CollectorId = Employee.EmployeeId, FromDate, ToDate };
            Result<List<InstallmentModel>>? result = await unitOfWork.Service<InstallmentModel>()
                .GetListOfObject($"{installmentController}/GetPaymentsForCollectorBetweenTwoDays", obj);
            if(result!.Succeeded)
                Installments = [.. result.Data];
        }
        else if(IsTwoDatesChecked)
        {
            var obj = new { FromDate, ToDate };
            var result = await unitOfWork.Service<InstallmentModel>()
                .GetListOfObject($"{installmentController}/GetPaymentsBetweenTwoDays", obj);
            if(result!.Succeeded)
                Installments = [.. result.Data];
        }
        else
        {
            var result = await unitOfWork.Service<InstallmentModel>()
                .GetAllAsync($"{installmentController}/GetPaymentsToDay/{Employee.EmployeeId}");
            if(result.Succeeded)
                Installments = [.. result.Data];
        }
        Amount = Installments.Sum(x => x.Value);
    }

    [RelayCommand]
    public async Task GetEmployees()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>()
            .GetAllAsync($"{employeeController}/getallLite");
        if(result.Succeeded)
        {
            Employees = new ObservableCollection<EmployeeLiteModel>(result.Data);
        }
        else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task PrintCustomers()
    {
        if(Installments.Count > 0)
        {
            FileInfo? file = GetFileInfo();
            if(file == null) return;

            var dt = new DataTable();
            DataColumn[] columns = [];
            dt.Columns.Add("اسم العميل", typeof(string));
            dt.Columns.Add("تليفون", typeof(string));
            dt.Columns.Add("تاريخ الدفع", typeof(DateTime));
            dt.Columns.Add("القيمة", typeof(int));
            dt.Columns.Add("الباقي", typeof(int));
            dt.Columns.Add("ملاحظات", typeof(string));
            dt.Columns.Add("المحصل", typeof(string));
            dt.Columns.Add("المنطقة", typeof(string));

            dt.Columns.AddRange(columns);

            foreach(var installment in Installments)
                dt.Rows.Add(installment.CustomerName,
                    installment.CustomerPhone,
                    installment.PayedOn.Date,
                    (int)installment.Value,
                    (int)installment.Balance,
                    installment.Notes,
                    installment.EmployeeName,
                    installment.VillageName);



            using(var package = new ExcelPackage(file))
            {
                var month = DateTime.Now.Date.Month;
                var worksheet = package.Workbook.Worksheets.Add("تحصيل");
                worksheet.View.RightToLeft = true;
                worksheet.Cells["A1"].Value = $"قائمة العملاء الذين تم تحصيلهم ";
                worksheet.Cells["A1:C1"].Merge = true;
                worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.Font.Size = 24;
                worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

                var rang = worksheet.Cells["A2"].LoadFromDataTable(dt, true);
                rang.AutoFitColumns();
                var tbl = worksheet.Tables.Add(rang, "DistributionCustomers");
                tbl.Columns["تاريخ الدفع"].DataStyle.NumberFormat.Format = "dd/MM/yyyy";
                tbl.Columns["القيمة"].DataStyle.NumberFormat.Format = "0";
                tbl.TableStyle = OfficeOpenXml.Table.TableStyles.Medium6;
                await package.SaveAsync();

            }

        }
    }

    private static FileInfo? GetFileInfo()
    {
        SaveFileDialog saveFileDialog = new()
        {
            Filter = "Excel File(*.xlsx)|*.xlsx",
            Title = "Export to excel",
            //InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            OverwritePrompt = true
        };
        bool selected = saveFileDialog.ShowDialog() ?? false;
        if(!selected)
            return null;
        FileInfo file = new(saveFileDialog.FileName);
        return file;
    }

}

