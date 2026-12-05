using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class SalesRepresentativeQueryViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    const string saleController = "SaleOrder";
    const string employeeController = "Employee";

    [ObservableProperty] DateTime _fromDate = DateTime.Now;
    [ObservableProperty] DateTime _toDate = DateTime.Now;

    // Agrigations
    [ObservableProperty] int _customerCount;
    [ObservableProperty] int _ROCount;
    [ObservableProperty] int _SevenLevelsCount;
    [ObservableProperty] int _fiveLevelsCount;
    //******************************
    [ObservableProperty] SalesRepresintativesOrdersQueryModel _salesRepresintativeModel = new();
    [ObservableProperty] ObservableCollection<SalesRepresintativesOrdersQueryModel> _salesRepresintativeQuery = [];

    [ObservableProperty]
    SalesRepresintativeItemsQuery _salesRepresentativeItems = new();

    [ObservableProperty]
    ObservableCollection<SalesRepresintativeItemsQuery> _salesRepresentativeItemsList = [];

    [ObservableProperty]
    EmployeeLiteModel _representative = new();

    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _representatives = [];

    [RelayCommand()]
    public async Task GetSalesRepresintativesQuery()
    {
        var query = new { FromDate, ToDate };

        Result<List<SalesRepresintativesOrdersQueryModel>>? response = await unitOfWork.Service<SalesRepresintativesOrdersQueryModel>()
            .GetListOfObject($"{saleController}/salesRepresintativeQuery", query);
        if(response!.Succeeded)
        {
            SalesRepresintativeQuery = new ObservableCollection<SalesRepresintativesOrdersQueryModel>(response.Data.OrderByDescending(x => x.SalesDate));
            CustomerCount = SalesRepresintativeQuery.Count;
        } else
            Validate(response.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand()]
    public async Task GetRepresentativeSalesItemsQuery()
    {
        if(Representative == null || Representative.EmployeeId == Guid.Empty) return;
        var query = new { Representative.EmployeeId, FromDate, ToDate };

        Result<List<SalesRepresintativeItemsQuery>>? response = await unitOfWork.Service<SalesRepresintativeItemsQuery>()
            .GetListOfObject($"{saleController}/salesRepresentativesItemsQuery", query);
        if(response.Succeeded)
        {
            SalesRepresentativeItemsList = new ObservableCollection<SalesRepresintativeItemsQuery>(response.Data.OrderBy(c => c.ProductCount));
            CustomerCount = SalesRepresintativeQuery.Count;
        } else
            Validate(response.Message, "Error", InfoBarSeverity.Error);
    }


    [RelayCommand]
    public async Task GetEmployees()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallLite");
        if(result.Succeeded)
        {
            var rep = result.Data.Where(x => x.DepartmentId == Guid.Parse("01A18DBB-7800-7114-9226-79F5F1C6FD4A"))
                .OrderBy(x => x.EmployeeName)
                .ToList();
            Representatives = new ObservableCollection<EmployeeLiteModel>(rep);
        } else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task PrintToExcel()
    {
        var file = GetFileInfo();
        var dt = new DataTable();
        dt.Columns.Add("اسم العميل", typeof(string));
        dt.Columns.Add("التليفون", typeof(string));
        dt.Columns.Add("العنوان", typeof(string));
        dt.Columns.Add("عدد", typeof(int));
        dt.Columns.Add("اسم الجهاز", typeof(string));
        dt.Columns.Add("نوع الفاتورة", typeof(string));
        dt.Columns.Add("تاريخ التركيب", typeof(string));
        dt.Columns.Add("اجمالي", typeof(int));
        dt.Columns.Add("المدفوع", typeof(int));
        dt.Columns.Add("الباقي", typeof(int));
        dt.Columns.Add("القرية", typeof(string));
        dt.Columns.Add("اسم المندوب");

        foreach(var item in SalesRepresintativeQuery)
            dt.Rows.Add(
                item.CustomerName,
                item.Phone,
                item.Address,
                item.ProductCount,
                item.ProductNames,
                item.InvoiceType,
                item.SalesDate.ToString("dd/MM/yyyy"),
                item.Total,
                item.Payed,
                item.Remainnig,
                item.VillageName,
                item.EmployeeName);

        using(var package = new ExcelPackage(file))
        {
            var month = DateTime.Now.Date.Month;
            var worksheet = package.Workbook.Worksheets.Add("مبيعات");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"مبيعات الفترة من {FromDate:d} حتى الفترة الى {ToDate:d}";
            worksheet.Cells["A1:C4"].Merge = true;
            worksheet.Cells["A1"].Style.WrapText = false;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Column(1).Style.WrapText = false;
            worksheet.Column(1).Width = 100D;
            worksheet.Row(1).Style.Font.Size = 20;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "Dist");
            tbl.TableStyle = OfficeOpenXml.Table.TableStyles.Medium6;
            //tbl.Columns[5].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            await package.SaveAsync();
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

