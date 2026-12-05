using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class ReturnSalesQueryViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    private const string ReturnSaleOrderController = "ReturnSaleOrder";
    private const string employeeController = "Employee";

    [ObservableProperty] DateTime _searchedDate = DateTime.Now;
    [ObservableProperty] ReturnSalesQueryModel _returnedOrder = new();
    [ObservableProperty] ObservableCollection<ReturnSalesQueryModel> _returnedSalesList = [];

    [ObservableProperty] SalesRepresintativeItemsQuery _salesRepresentativeItems = new();
    [ObservableProperty] ObservableCollection<SalesRepresintativeItemsQuery> _salesRepresentativeItemsList = [];

    [ObservableProperty] EmployeeLiteModel _representative = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _representatives = [];

    [RelayCommand]
    public async Task Show()
    {
        object obj = new { RepresintativeId = Representative.EmployeeId, FromDate = SearchedDate };
        Result<List<ReturnSalesQueryModel>>? result = await unitOfWork.Service<ReturnSalesQueryModel>()
            .GetListOfObject($"{ReturnSaleOrderController}/getorders", obj);
        if(result.Succeeded)
        {
            ReturnedSalesList = new ObservableCollection<ReturnSalesQueryModel>(result.Data);
        }

        if(Representative == null || Representative.EmployeeId == Guid.Empty) return;
        Result<List<SalesRepresintativeItemsQuery>>? response = await unitOfWork.Service<SalesRepresintativeItemsQuery>()
            .GetListOfObject($"{ReturnSaleOrderController}/GetItems", obj);
        if(response.Succeeded)
        {
            SalesRepresentativeItemsList = new ObservableCollection<SalesRepresintativeItemsQuery>(response.Data.OrderBy(c => c.ProductCount));
        } else
            Validate(response.Message, "Error", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task StartUp()
    {
        await GetEmployees();
    }

    [RelayCommand()]
    public async Task GetRepresentativeSalesItemsQuery()
    {
        if(Representative == null || Representative.EmployeeId == Guid.Empty) return;
        object obj = new { RepresintativeId = Representative.EmployeeId, FromDate = SearchedDate };
        Result<List<SalesRepresintativeItemsQuery>>? response = await unitOfWork.Service<SalesRepresintativeItemsQuery>()
            .GetListOfObject($"{ReturnSaleOrderController}/GetItems", obj);
        if(response.Succeeded)
        {
            SalesRepresentativeItemsList = new ObservableCollection<SalesRepresintativeItemsQuery>(response.Data.OrderBy(c => c.ProductCount));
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

}
