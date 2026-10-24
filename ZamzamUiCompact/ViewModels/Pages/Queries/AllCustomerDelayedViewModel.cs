using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class AllCustomerDelayedViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    const string installmentController = "Installment";
    [ObservableProperty] InstallmentCollectorDelayModel _delayedCustomer = new();
    [ObservableProperty] ObservableCollection<InstallmentCollectorDelayModel> _delayedCustomerCollection = [];
    [ObservableProperty] decimal _TotalDelayed;

    [RelayCommand]
    public async Task GetDelayedCustomers()
    {
        var list = await unitOfWork.Service<InstallmentCollectorDelayModel>()
            .GetAllAsync($"{installmentController}/GetAllDelayed");
        if(list.Succeeded)
        {
            DelayedCustomerCollection = [.. list.Data.OrderBy(x => x.Collector).ThenBy(x => x.VillageName)];
            TotalDelayed = list.Data.Sum(x => x.InstalmentValue);
        }
    }

    [RelayCommand]
    public async Task Print()
    {
        FileInfo file = GetFileInfo() ?? new(@"C:\سواقط.xlsx");

        await SaveExcelFile(DelayedCustomerCollection, file);
    }

    private async Task SaveExcelFile(ObservableCollection<InstallmentCollectorDelayModel> delayedCustomerCollection, FileInfo file)
    {
        if(!delayedCustomerCollection.Any())
            return;
        var dt = new DataTable();
        dt.Columns.Add("اسم العميل", typeof(string));
        dt.Columns.Add("التليفون", typeof(string));
        dt.Columns.Add("العنوان", typeof(string));
        dt.Columns.Add("الرصيد", typeof(int));
        dt.Columns.Add("قيمة القسط", typeof(int));
        dt.Columns.Add("اخر عملية دفع", typeof(DateTime));
        dt.Columns.Add("المنطقة", typeof(string));
        dt.Columns.Add("المحصل", typeof(string));

        foreach(var item in delayedCustomerCollection)
            dt.Rows.Add(
                item.CustomerName,
                item.Phone,
                item.Address,
                (int)item.Balance,
                (int)item.InstalmentValue,
                item.LastPayment.Date,
                item.VillageName,
                item.Collector);

        using(var package = new ExcelPackage(file))
        {

            var worksheet = package.Workbook.Worksheets.Add($"سواقط ");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"سواقط ";
            worksheet.Cells["A1:C1"].Merge = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 24;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "delayed");
            tbl.Columns[5].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            tbl.Columns[4].DataStyle.NumberFormat.Format = "0";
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
