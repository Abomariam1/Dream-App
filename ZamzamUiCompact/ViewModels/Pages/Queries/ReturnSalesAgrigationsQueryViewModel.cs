using System.Data;
using ZamzamUiCompact.Models.Pivots;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;
public partial class ReturnSalesAgrigationsQueryViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    const string returnSalesController = "ReturnSaleOrder";

    [ObservableProperty] DateTime _pivotDate = DateTime.Now;

    [ObservableProperty] DataTable _returnSalesItemsTable = new();
    static int _count = 0;

    [RelayCommand]
    public async Task GetItemsPivot()
    {
        Result<List<SalesRepresItemsObject>>? table = await GetPivot($"{returnSalesController}/getPivot/", PivotDate);
        var pivot = table.Data;
        var piv = pivot.GroupBy(x => x.RepresintativeItem)
            .ToDictionary(g => g.Key,
                g => g.ToDictionary(
                    x => x.ProductName,
                    x => x.GrandQuantity
                    ));

        var result = new DataTable();

        //Add Columns
        result.Columns.Add("المناديب", typeof(string));
        var columns = piv.SelectMany(x => x.Value.Keys)
            .Distinct();
        foreach(var key in columns)
        {
            result.Columns.Add($"{key}", typeof(int));
        }
        result.Columns.Add("الاجمالي", typeof(string));
        // Add Rows
        _count = 0;
        foreach(var row in piv)
        {
            var newRow = result.NewRow();
            //newRow[row.Key] = row.Key;
            newRow["المناديب"] = row.Key;
            foreach(var date in row.Value)
            {
                newRow[date.Key] = date.Value;

            }
            newRow["الاجمالي"] = row.Value.Sum(x => x.Value);

            result.Rows.Add(newRow);
            _count++;

        }
        var final = result.NewRow();
        final["المناديب"] = "الاجمالي";

        Dictionary<string, int> sums = [];
        foreach(DataColumn col in result.Columns)
        {
            if(col.DataType == typeof(int))
            {
                int sum = result.AsEnumerable().Sum(c => c.Field<int?>(col) ?? 0);
                sums.Add(col.ColumnName, sum);
                final[col.ColumnName] = sum;
            }
        }

        final["الاجمالي"] = sums.AsEnumerable().Sum(c => c.Value);
        result.Rows.Add(final);

        ReturnSalesItemsTable = result;
        ////-----------------------------

    }

    private DataTable ConvertToDataTable(Dictionary<string, Dictionary<Dictionary<string, string>, int>> pivotTable)
    {
        var result = new DataTable();

        //Add Columns
        result.Columns.Add("المناديب", typeof(string));
        foreach(var key in pivotTable.Keys.Distinct().OrderBy(d => d))
        {
            result.Columns.Add($"{key}", typeof(int));
        }

        // Add Rows

        foreach(var row in pivotTable)
        {
            var newRow = result.NewRow();
            //newRow[row.Key] = row.Key;
            foreach(var date in row.Value)
            {
                newRow["المناديب"] = date.Key;
                newRow[row.Key] = date.Value;

            }
            result.Rows.Add(newRow);


        }

        return result;
    }

    private async Task<Result<List<SalesRepresItemsObject>>> GetPivot(string uri, DateTime date)
    {
        try
        {
            Result<List<SalesRepresItemsObject>>? pivot = await unitOfWork.Service<SalesRepresItemsObject>().GetPivot($"{uri}{date.Date:yyyy-MM-dd}");
            return pivot;
        }
        catch(Exception ex)
        {
            _ = ex.Message;
            Result<List<SalesRepresItemsObject>> value = new();
            return value;
        }
    }

}
