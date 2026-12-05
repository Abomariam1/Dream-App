using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.Common;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class ReturnSalesViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : OrderViewModel
{
    //private variables
    const string employeeController = "Employee";
    const string customerController = "Customer";
    const string saleController = "SaleOrder";
    const string reSaleController = "ReturnSaleOrder";
    const string installmentController = "Installment";


    // Customer
    [ObservableProperty] ObservableCollection<CustomerLiteModel> _customers = [];
    [ObservableProperty] CustomerLiteModel _customer = new();
    [ObservableProperty] Guid _customerId;
    [ObservableProperty] decimal _balance;

    [ObservableProperty] string _village = string.Empty;
    [ObservableProperty] string _city = string.Empty;
    [ObservableProperty] int _billsCount;

    [ObservableProperty] Guid _contractId;
    [ObservableProperty] int _oldQuantity;
    [ObservableProperty] decimal _oldprice;
    [ObservableProperty] decimal _oldDiscount;
    [ObservableProperty] string _resonForReturn = "";
    //************************************

    [ObservableProperty] CustomSaleOrderModel _searchedOrder = new();
    [ObservableProperty] ObservableCollection<CustomSaleOrderModel> _searchedOrderList = [];


    //public methods

    [RelayCommand]
    public async Task GetAll()
    {
        Employees = await GetEmployeeModelsAsync();
        await GetCustomersLite();
    }

    [RelayCommand]
    public void AddReturnOrderDetails()
    {
        if(Price > Oldprice)
        {
            Validate($"سعر المرتجع اكبر من سعر البيع : سعر البيع {Oldprice}", "Error", InfoBarSeverity.Error);
            return;
        }
        if(Quantity > OldQuantity)
        {
            Validate($"كمية المرتجع اكبر من كمية البيع : كمية البيع {OldQuantity}", "Error", InfoBarSeverity.Error);
            return;
        }
        AddOrderDetails();
    }

    [RelayCommand]
    public async Task AddInvoice()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        if(OrderDetails.Count <= 0)
        {
            Validate("يجب اضافة اصناف اولا", "Error", InfoBarSeverity.Error);
            return;
        }

        if(InvoceType == 0 && TotalRemaining > 0)
        {
            Validate("لايجب ان يكون هناك باقي في فاتورة كاش...", "Error", InfoBarSeverity.Error);
            return;
        }
        if(Employee == null || Employee.EmployeeId == Guid.Empty)
        {
            Validate("يجب اختيار المستلم اولا!!!", "Error", InfoBarSeverity.Error);
            return;
        }

        if(string.IsNullOrEmpty(ResonForReturn))
        {
            Validate("يجب كتابة سبب الاسترجاع!!!", "Error", InfoBarSeverity.Error);
            return;
        }
        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = "هل تريد اضافة فاتورة مرتجع مبيعات جديدة؟",
            Title = "مرتجع مبيعات",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(cmd.HasFlag(ContentDialogResult.Primary))
        {

            ReturnSaleModel? reSaleOrder = new()
            {
                OrderId = SearchedOrder.OrderId,
                CustomerId = Customer.CustomerId,
                OrderDate = OrderDate,
                TotalPrice = TotalPrice,
                TotalDiscount = TotalDiscount,
                TotalPayed = TotalPayed,
                TotalRemaining = TotalRemaining,
                InvoiceType = 0,
                OrderDetails = [.. OrderDetails],
                ContractId = ContractId,
                EmployeeId = Employee.EmployeeId,
                ResonForReturn = ResonForReturn,
            };
            Result<ReturnSaleModel>? result = await unitOfWork.Service<ReturnSaleModel>().AddAsync(reSaleController, reSaleOrder);
            if(result.Succeeded)
            {
                Validate(result.Message, "Success", InfoBarSeverity.Success);
                return;
            }
            Validate(result.Message, "Error", InfoBarSeverity.Error);
        }
    }

    [RelayCommand]
    public async Task GetCustomersLite()
    {
        Result<List<CustomerLiteModel>>? result = await unitOfWork.Service<CustomerLiteModel>().GetAllAsync($"{customerController}/getCustomersLite");
        if(!result.Succeeded)
        {
            Validate("فشل في جلب بيانات العملاء", "Error", InfoBarSeverity.Error);
        }
        Customers = new ObservableCollection<CustomerLiteModel>(result.Data.OrderBy(x => x.CustomerName));
    }

    [RelayCommand]
    public async Task GetOrdersByCustomer()
    {
        if(Customer == null || Customer.CustomerId == Guid.Empty)
        {
            Validate("يجب اختيار عميل للبحث", "بحث عن مبيعات عميل", InfoBarSeverity.Error);
            return;
        }

        Result<List<CustomSaleOrderModel>>? orders = await unitOfWork.Service<CustomSaleOrderModel>()
            .GetAllAsync($"{saleController}/GetSalesByCustomer/{Customer.CustomerId}");
        if(orders.Succeeded)
        {
            List<CustomSaleOrderModel>? data = orders.Data;
            SearchedOrderList = new ObservableCollection<CustomSaleOrderModel>(data);
        }
        var balance = await unitOfWork.Service<CustomerInstallmentLiteModel>()
            .GetByIdAsync($"{installmentController}/GetCustomerById/{Customer.CustomerId}");
        if(balance.Succeeded)
        {
            var data = balance.Data;
            Balance = data.Balance;
            Village = data.Villagename;
            City = data.CityName;
            BillsCount = SearchedOrderList.Count;
        }
    }

    [RelayCommand]
    public void FillOrder()
    {
        if(SearchedOrder is null || SearchedOrder.OrderId == Guid.Empty) return;
        ContractId = SearchedOrder.OrderId;
        TotalPrice = SearchedOrder.TotalPrice;
        TotalDiscount = SearchedOrder.TotalDiscount;
        TotalPayed = SearchedOrder.TotalPayed;
        TotalRemaining = SearchedOrder.TotalRemaining;
        OrderDetails.Clear();
        foreach(var dt in SearchedOrder.OrderDetails)
        {
            Product = new ProductLite { ProductId = dt.ProductId, ProductName = dt.ProductName };
            Quantity = dt.Quantity;
            Price = dt.Price;
            Discount = dt.Discount;
            Products.Add(Product);
            Oldprice = dt.Price;
            OldQuantity = dt.Quantity;
            OldDiscount = dt.Discount;
            AddOrderDetails();
        }
        ;
    }

    //private methods
    private async Task<ObservableCollection<EmployeeLiteModel>> GetEmployeeModelsAsync()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallLite");
        if(!result.Succeeded)
        {
            Validate("فشل في جلب بيانات العملاء", "Error", InfoBarSeverity.Error);
            return [];
        }
        return new ObservableCollection<EmployeeLiteModel>(result.Data);
    }


}
