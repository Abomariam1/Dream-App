using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;
public partial class SalesInstallmentsViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    private const string sales = "SaleOrder";

    [ObservableProperty] DateTime _fromDate = DateTime.Now;
    [ObservableProperty] DateTime _toDate = DateTime.Now;

    [ObservableProperty] ObservableCollection<SalesInstalmentModel> _salesInstallmentsList = [];

    [RelayCommand]
    public async Task Show()
    {
        var obj = new { StartDate = FromDate, EndDate = ToDate };
        Result<List<SalesInstalmentModel>>? result = await unitOfWork.Service<SalesInstalmentModel>()
            .GetListOfObject($"{sales}/getSalesInstallmentsBetweenDates", obj);
        if(result.Succeeded)
        {
            SalesInstallmentsList = new ObservableCollection<SalesInstalmentModel>(result.Data
                .OrderBy(x => x.VillageName)
                .ThenBy(x => x.Address));
        }
        else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task Print()
    {
        FileInfo file = GetFileInfo() ?? new(@"C:\سواقط.xlsx");

        SaveExcelFile(SalesInstallmentsList, file);

    }
    private void SaveExcelFile(ObservableCollection<SalesInstalmentModel> SalesInstallmentsData, FileInfo file)
    {
        var dt = new DataTable();
        dt.Columns.Add("اسم العميل", typeof(string));
        dt.Columns.Add("التليفون", typeof(string));
        dt.Columns.Add("العنوان", typeof(string));
        dt.Columns.Add("عددالاجهزة", typeof(int));
        dt.Columns.Add("اسماء الاجهزة", typeof(string));
        dt.Columns.Add("القرية", typeof(string));
        dt.Columns.Add("تاريخ البيع", typeof(DateTime));
        dt.Columns.Add("اخر عملية دفع", typeof(DateTime));
        dt.Columns.Add("الاجمالي", typeof(int));
        dt.Columns.Add("المدفوع", typeof(int));
        dt.Columns.Add("المتبقي", typeof(int));
        dt.Columns.Add("المندوب", typeof(string));
        dt.Columns.Add("المحصل", typeof(string));

        foreach(var item in SalesInstallmentsData)
            dt.Rows.Add(
                item.CustomerName,
                item.Phone,
                item.Address,
                item.ProductsCount,
                item.ProductName,
                item.VillageName,
                item.SalesDate.Date,
                item.LastPayment.Date,
                (int)item.Total,
                (int)item.Payed,
                (int)item.Remainnig,
                item.DelegateName,
                item.CollectorName);

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"مبيعات اجلة");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"مبيعات اجلة من الفترة {FromDate.ToShortDateString()} الى الفترة {ToDate.ToShortDateString()}";
            worksheet.Cells["A1:C1"].Merge = true;
            worksheet.Cells["A1"].Style.Font.Size = 24;
            worksheet.Cells["A1"].Style.Font.Color.SetColor(Color.Blue);
            ExcelRangeBase? rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "newSales");
            tbl.Columns["تاريخ البيع"].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            tbl.Columns["اخر عملية دفع"].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            tbl.Columns["الاجمالي"].DataStyle.NumberFormat.Format = "####,##";
            tbl.Columns["المدفوع"].DataStyle.NumberFormat.Format = "####,##";
            tbl.Columns["المتبقي"].DataStyle.NumberFormat.Format = "####,##";

            tbl.TableStyle = OfficeOpenXml.Table.TableStyles.Medium6;
            package.Save();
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
