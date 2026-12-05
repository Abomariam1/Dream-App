using OfficeOpenXml;
using System.Data;
using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Pivots;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class CitiesCollectorPivotViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    private const string controller = "CollectorVillage";

    [ObservableProperty()] DataTable _pivotModels = new();

    [ObservableProperty] EmployeeLiteModel _collector = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _collectorList = [];

    [ObservableProperty] ObservableCollection<CollectorCustomerDistributionModel> _customers = [];

    [RelayCommand]
    public async Task GetCollectorsDistribution()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>()
            .GetPivot($"{controller}/GetCollectorDistribution");
        if(result.Succeeded)
        {

            CollectorList = [.. result.Data.OrderBy(x => x.EmployeeName)];
        }

    }

    [RelayCommand()]
    public async Task GetCitiesCOllectorItemsPivot()
    {
        Result<List<VillgaesProductsPivotModel>>? result = await unitOfWork.Service<VillgaesProductsPivotModel>()
            .GetPivot($"{controller}/GetCollectorVillagePivot");

        if(result.Succeeded)
        {
            PivotModels?.Clear();
            var table = result.Data.GroupBy(x =>
            new
            {
                x.VillageName,
                x.CollectorName
            })
            .ToDictionary(g => g.Key,
            g => g.ToDictionary(
                s => s.ProductName,
                s => s.Quantity));

            var data = new DataTable();
            data.Columns.Add("البلد");
            Dictionary<string, int> values = [];
            var cols = table.SelectMany(x => x.Value.Keys).Distinct();
            foreach(var col in cols)
            {
                data.Columns.Add($"{col}", typeof(int));
                values.Add(col, 0);
            }
            data.Columns.Add("المحصل");


            //Add Rows

            foreach(var row in table)
            {
                var newRow = data.NewRow();
                newRow["البلد"] = row.Key.VillageName;
                foreach(var item in row.Value)
                {
                    newRow[item.Key] = item.Value;
                    values[item.Key] += item.Value;
                }
                newRow["المحصل"] = row.Key.CollectorName;
                data.Rows.Add(newRow);

            }

            var total = data.NewRow();
            total[0] = "الاجمالى";
            foreach(DataColumn col in data.Columns)
            {
                if(col.DataType == typeof(int))
                {
                    var dd = values[col.ColumnName];
                    total[col.ColumnName] = dd;
                }
            }
            data.Rows.Add(total);
            PivotModels = data;
        }
    }

    [RelayCommand]
    public async Task GetCollectorCustomersDistribution()
    {
        if(Collector is null || Collector.EmployeeId == Guid.Empty)
            return;

        Result<List<CollectorCustomerDistributionModel>>? result = await unitOfWork.Service<CollectorCustomerDistributionModel>()
            .GetAllAsync($"{controller}/GetCollectorCustomersDistribution/{Collector.EmployeeId}");

        if(result.Succeeded)
        {
            Customers = [.. result.Data.OrderBy(x => x.VillageName)];
        }
    }

    [RelayCommand]
    public async Task PrintToExcel()
    {
        var file = GetFileInfo();
        using(var package = new ExcelPackage(file))
        {
            var month = DateTime.Now.Date.Month;
            var worksheet = package.Workbook.Worksheets.Add("توزيع");
            worksheet.View.RightToLeft = true;
            worksheet.Cells["A1"].Value = $"توزيع المناطق على المحصلين لشهر {month}";
            worksheet.Cells["A1:C1"].Merge = true;
            worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Row(1).Style.Font.Size = 24;
            worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

            var rang = worksheet.Cells["A5"].LoadFromDataTable(PivotModels, true);
            rang.AutoFitColumns();
            var tbl = worksheet.Tables.Add(rang, "Dist");
            //tbl.Columns[5].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
            await package.SaveAsync();
        }

    }

    [RelayCommand]
    public async Task PrintAsync()
    {
        if(Customers.Count > 0)
        {
            DataTable dt = new DataTable();
            DataColumn[] columns =
                [
                new DataColumn("اسم العميل", typeof(string), null),
                new DataColumn("تليفون", typeof(string), null),
                new DataColumn("عنوان", typeof(string), null),
                new DataColumn("رصيد", typeof(int), null),
                new DataColumn("قيمة القسط", typeof(decimal), null),
                new DataColumn("تاريخ الشراء", typeof(DateTime), null),
                new DataColumn("المنطقة", typeof(string), null)
                ];
            dt.Columns.AddRange(columns);
            foreach(var cust in Customers)
            {
                var newRow = dt.NewRow();
                newRow["اسم العميل"] = cust.CustomerName;
                newRow["تليفون"] = cust.CustomerPhone;
                newRow["عنوان"] = cust.CustomerAddress;
                newRow["رصيد"] = cust.Balance;
                newRow["قيمة القسط"] = cust.InstallmentValue;
                newRow["تاريخ الشراء"] = cust.LastPayment.ToShortDateString();
                newRow["المنطقة"] = cust.VillageName;
                dt.Rows.Add(newRow);
            }
            var file = GetFileInfo();
            using(var package = new ExcelPackage(file))
            {
                var month = DateTime.Now.Date.Month;
                var worksheet = package.Workbook.Worksheets.Add("توزيع");
                worksheet.View.RightToLeft = true;
                worksheet.Cells["A1"].Value = $"العملاء الجدد للمحصل {Collector.EmployeeName} لشهر {month}";
                worksheet.Cells["A1:C1"].Merge = true;
                worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.Font.Size = 24;
                worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

                var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
                rang.AutoFitColumns();
                var tbl = worksheet.Tables.Add(rang, "DistributionCustomers");
                tbl.Columns["تاريخ الشراء"].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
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
