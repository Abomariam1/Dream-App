using Microsoft.Win32;
using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Maintenances;

namespace ZamzamUiCompact.ViewModels.Pages.MaintenanceViewModels;

public partial class PrintToMaintenanceViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    private readonly string maintenanceController = "Maintenance";

    [ObservableProperty] int _customerCount;
    [ObservableProperty()] ObservableCollection<PrintCustomersToMaintenanceModel> _customers = [];

    [ObservableProperty] VillageLiteModel _village = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _villages = [];
    [ObservableProperty] ObservableCollection<VillageLiteModel> _villagesToPrint = [];

    [RelayCommand]
    public async Task GetVillages()
    {
        var result = await unitOfWork.Service<VillageLiteModel>().GetAllAsync($"{maintenanceController}/villages");
        if(result.Succeeded)
            Villages = [.. result.Data.OrderBy(x => x.VillageName)];
    }

    [RelayCommand]
    public void AddVillage()
    {
        if(VillagesToPrint.FirstOrDefault(x => x.VillageId == Village.VillageId) is not null) return;
        VillagesToPrint.Add(Village);
    }

    [RelayCommand]
    public void RemoveVillage()
    {
        if(VillagesToPrint.FirstOrDefault(x => x.VillageId == Village.VillageId) is not null)
            VillagesToPrint.Remove(Village);
    }


    [RelayCommand]
    public async Task Show()
    {
        List<int> list = VillagesToPrint.Select(x => x.VillageId).ToList();
        var result = await unitOfWork.Service<PrintCustomersToMaintenanceModel>()
            .GetListOfObject($"{maintenanceController}/print", list);
        if(result.Succeeded)
        {
            Customers = [.. result.Data];
        }

    }


    [RelayCommand]
    public async Task Print()
    {
        if(Customers.Count <= 0) return;

        var file = GetFileInfo();
        using(var package = new ExcelPackage(file))
        {
            var dt = new DataTable();
            dt.Columns.Add("اسم العميل", typeof(string));
            dt.Columns.Add("تليفون", typeof(string));
            dt.Columns.Add("عنوان", typeof(string));
            dt.Columns.Add("البلد", typeof(string));
            dt.Columns.Add("الشموع الواجب تغييرها", typeof(string));

            foreach(var custom in Customers)
            {
                dt.Rows.Add(custom.CustomerName,
                    custom.Phone,
                    custom.Address,
                    custom.Village,
                    custom.Candles);
            }

            var month = DateTime.Now.Date.Month;
            var worksheet = package.Workbook.Worksheets.Add("صيانة");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"صيانة شموع";
            worksheet.Cells["A1:C1"].Merge = true;
            worksheet.Row(1).Style.Font.Size = 24;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A2"].LoadFromDataTable(dt, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "Maintenance");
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

