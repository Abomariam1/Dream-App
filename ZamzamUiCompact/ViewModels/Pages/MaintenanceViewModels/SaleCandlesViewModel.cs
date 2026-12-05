using ZamzamUiCompact.Models.Candle;
using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Maintenances;

namespace ZamzamUiCompact.ViewModels.Pages.MaintenanceViewModels;

public partial class SaleCandlesViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    private readonly string candleController = "Candle";
    private readonly string maintenanceController = "Maintenance";
    private readonly string employeeController = "Employee";


    [ObservableProperty] VillageLiteModel _village = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _villages = [];

    [ObservableProperty] CustomerLiteModel _customer = new();
    [ObservableProperty] ObservableCollection<CustomerLiteModel> _customers = [];

    [ObservableProperty] CandleLiteModel _candle = new();
    [ObservableProperty] ObservableCollection<CandleLiteModel> _candles = [];

    [ObservableProperty] MaintenanceItemModel _item = new();
    [ObservableProperty] ObservableCollection<MaintenanceItemModel> _items = [];

    [ObservableProperty] EmployeeLiteModel _employee = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _employees = [];

    [ObservableProperty] MaintenanceModel _maintenance = new();
    [ObservableProperty] ObservableCollection<MaintenanceModel> _maintenances = [];

    [ObservableProperty] MaintenanceFullDetailsModel _maintenanceFullDetail = new();
    [ObservableProperty] ObservableCollection<MaintenanceFullDetailsModel> _maintenanceFullDetails = [];


    [ObservableProperty] DateTime _orderDate = DateTime.Now;
    [ObservableProperty] decimal _price;
    [ObservableProperty] int _quantity;

    [ObservableProperty] string _notes = string.Empty;

    [RelayCommand]
    public async Task GetVillages()
    {
        var result = await unitOfWork.Service<VillageLiteModel>().GetAllAsync($"{maintenanceController}/villages");
        if(result.Succeeded)
            Villages = [.. result.Data.OrderBy(x => x.VillageName)];
    }

    [RelayCommand]
    public async Task GetCustomers()
    {
        if(Village is null || Village.VillageId == Guid.Empty) return;
        var result = await unitOfWork.Service<CustomerLiteModel>()
            .GetAllAsync($"{maintenanceController}/custmers/{Village.VillageId}");
        if(result.Succeeded)
            Customers = [.. result.Data.OrderBy(x => x.CustomerName)];
    }

    [RelayCommand]
    public async Task GetItems()
    {
        if(Customer is null || Customer.CustomerId == Guid.Empty) return;

        var result = await unitOfWork.Service<MaintenanceItemModel>()
            .GetAllAsync($"{maintenanceController}/items/{Customer.CustomerId}");
        if(result.Succeeded)
        {
            Items = [.. result.Data.OrderBy(x => x.CategoryName)];
            Candles = new ObservableCollection<CandleLiteModel>(Items[0].Candles.OrderBy(x => x.CandleName));
        }
        var full = await unitOfWork.Service<MaintenanceFullDetailsModel>()
            .GetAllAsync($"{maintenanceController}/details/{Customer.CustomerId}");
        if(result.Succeeded)
        {
            MaintenanceFullDetails = [.. full.Data.OrderBy(x => x.CandleName)];
        }

    }

    [RelayCommand]
    public async Task GetMaintenances()
    {
        var result = await unitOfWork.Service<MaintenanceModel>().GetAllAsync(candleController);
        if(result.Succeeded)
            Maintenances = [.. result.Data];

    }

    [RelayCommand]
    public async Task GetEmployees()
    {
        var result = await unitOfWork.Service<EmployeeLiteModel>()
            .GetAllAsync($"{employeeController}/getallLite");
        if(result.Succeeded)
            Employees = [.. result.Data];

    }

    [RelayCommand]
    public async Task GetCandles()
    {
        var result = await unitOfWork.Service<CandleLiteModel>().GetAllAsync(candleController);
        if(result.Succeeded)
            Candles = [.. result.Data];
    }

    [RelayCommand]
    public async Task AddInvoice()
    {
        var invoice = new SaleCandleModel
        {
            MaintenanceId = Item.MaintenanceId,
            CustomerId = Customer.CustomerId,
            CandleId = Candle.CandleId,
            EmployeeId = Employee.EmployeeId,
            MaintenanceDate = OrderDate,
            Price = Price,
            Quantity = Quantity,
            Notes = Notes,
        };
        Result<SaleCandleModel>? result = await unitOfWork.Service<SaleCandleModel>()
            .AddAsync(maintenanceController, invoice);
    }

    [RelayCommand]
    public async Task EditInvoice()
    {
        await Task.CompletedTask;
    }
    [RelayCommand]
    public async Task DeleteInvoice()
    {
        await Task.CompletedTask;
    }

}

