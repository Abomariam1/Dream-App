using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.Common;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class SalesViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : OrderViewModel
{
    //private variables
    const string employeeController = "Employee";
    const string ProductController = "Product";
    const string villagController = "Village";
    const string cityController = "City";
    const string customerController = "Customer";
    const string saleController = "SaleOrder";
    const string installmentController = "Installment";

    // Customer
    [ObservableProperty] bool _isNewCustomer = true;
    [ObservableProperty] ObservableCollection<CustomerModel> _customers = [];
    [ObservableProperty] CustomerModel _customer = new();
    [ObservableProperty] Guid _customerId;

    [ObservableProperty]
    [MaxLength(100)]
    string _customerName = string.Empty;

    [ObservableProperty]
    [MaxLength(12)]
    string _phoneNumber1 = string.Empty;

    [ObservableProperty]
    [MaxLength(12)]
    string _phoneNumber2 = string.Empty;

    [ObservableProperty]
    [MaxLength(100)]
    string _Address1 = string.Empty;

    [ObservableProperty]
    [MaxLength(100)]
    string _Address2 = string.Empty;

    [ObservableProperty]
    long _nationalId;

    [ObservableProperty]
    [MaxLength(100, ErrorMessage = "لا يجب ان تزيد الملاحظات عن 100 حرف")]
    string _notes = string.Empty;

    [ObservableProperty] VillageModel _village = new();
    [ObservableProperty] ObservableCollection<VillageModel> _villageList = [];

    [ObservableProperty] CityModel _city = new();
    [ObservableProperty] ObservableCollection<CityModel> _cityList = [];

    [ObservableProperty] GovernorateModel _governorate = new();
    [ObservableProperty] ObservableCollection<GovernorateModel> _governorateList = [];

    //************************************
    //Search
    [ObservableProperty] CustomerLiteModel _searchCustomer = new();
    [ObservableProperty] ObservableCollection<CustomerLiteModel> _searchCustomerList = [];

    [ObservableProperty] CustomSaleOrderModel _searchedOrder = new();
    [ObservableProperty] ObservableCollection<CustomSaleOrderModel> _searchedOrderList = [];

    [ObservableProperty] ObservableCollection<CustomerLiteModel> _searchedCustomers = [];

    //****************
    // Invoice
    [ObservableProperty] decimal _installmentValue;
    [ObservableProperty] int _numOfInstallmentByMonths;
    [ObservableProperty] DateTime _endOfInstallmentDate = DateTime.Today.AddMonths(10);

    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _TeamEmployees = [];
    [ObservableProperty] EmployeeLiteModel _selectedTeamEmployee = new();
    //*********************************************************

    public ObservableCollection<CityModel> AllCities { get; private set; } = [];
    public ObservableCollection<VillageModel> AllVillages { get; private set; } = [];

    [ObservableProperty] CustomSaleOrderModel order = new();
    [ObservableProperty] ObservableCollection<CustomSaleOrderModel> _sales = [];
    [ObservableProperty] bool _isReturned;


    //**********************************************

    [ObservableProperty] string _villageName = string.Empty;
    [ObservableProperty] string _cityName = string.Empty;
    [ObservableProperty] int _billsCount;
    [ObservableProperty] decimal _balance;


    //*********************************************************
    // Queries

    //public methods

    [RelayCommand]
    public async Task GetAll()
    {

        Products = await GetProductsModelsAsync();
        GovernorateList = await GetGovernorateAsync();
        Employees = await GetEmployeeModelsAsync();
        Customers = await GetCustomersAsync();
        SearchCustomerList = new ObservableCollection<CustomerLiteModel>(GetCustomersLite());
    }

    [RelayCommand]
    public void AddEmployeeTeam()
    {
        if (SelectedTeamEmployee == null || SelectedTeamEmployee.EmployeeId == Guid.Empty)
            return;
        if (TeamEmployees.Contains(SelectedTeamEmployee))
        {
            Validate("تم اضافة المندوب الي الفرق", "المناديب", InfoBarSeverity.Warning);
            return;
        }
        TeamEmployees.Add(SelectedTeamEmployee);
    }

    [RelayCommand]
    public void RemovemployeeTeam()
    {
        if (SelectedTeamEmployee == null || TeamEmployees.Count <= 0)
            return;
        var indexemp = TeamEmployees.IndexOf(SelectedTeamEmployee);
        if (indexemp > -1)
            TeamEmployees.RemoveAt(indexemp);
    }

    [RelayCommand]
    public void NewOrder()
    {
        IsNewCustomer = true;
        Customer = new();
        CustomerId = Guid.Empty;
        CustomerName = PhoneNumber1 = PhoneNumber2 = Address1 = Address2 = Notes = "";
        NationalId = 0;
        Product = new();
        OrderDetails = [];
        OrderDate = DateTime.Now;
        InvoceType = 1;
        Employee = new();
        TeamEmployees = [];
        InstallmentValue = 0;
        OrderDetails.Clear();
        TotalPrice = TotalDiscount = NetPrice = TotalPayed = TotalRemaining = 0;
        CityList.Clear();
        VillageList.Clear();
        TotalRemaining = 0;
    }

    public override void AddOrderDetails()
    {
        base.AddOrderDetails();
        InstallmentValue += (Product.InstallmentValue * Quantity);
    }

    public override void RemoveOrderDetail(OrderDetailsModel detail)
    {
        base.RemoveOrderDetail(detail);
        InstallmentValue -= (Product.InstallmentValue * detail.Quantity);
        if (OrderDetails.Count == 0)
            InstallmentValue = 0;
        var dt = OrderDetail;
    }

    [RelayCommand]
    public async Task AddInvoice()
    {
        ValidateAllProperties();
        if (HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "اضافة فاتورة بيع", InfoBarSeverity.Error);
            return;
        }
        if (OrderDetails.Count <= 0)
        {
            Validate("يجب اضافة اصناف اولا", "اضافة فاتورة بيع", InfoBarSeverity.Error);
            return;
        }

        if (InvoceType == 0 && TotalRemaining > 0)
        {
            Validate("لايجب ان يكون هناك باقي في فاتورة كاش...", "اضافة فاتورة بيع", InfoBarSeverity.Error);
            return;
        }

        if (Employee is null || Employee.EmployeeId == Guid.Empty)
        {
            Validate("برجاء تحديد مسؤول المبيعات", "اضافة فاتورة بيع", InfoBarSeverity.Error);
            return;
        }
        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = "هل تريد اضافة فاتورة مبيعات جديدة؟",
            Title = "اضافة مبيعات",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if (cmd.HasFlag(ContentDialogResult.Primary))
        {
            CustomerModel customer = new();
            if (IsNewCustomer)
            {
                if (string.IsNullOrEmpty(CustomerName))
                {
                    Validate("برجاء ادخال اسم العميل", "اضافة فاتورة بيع", InfoBarSeverity.Error);
                    return;
                }
                if (Village is null || Village.VillageId == Guid.Empty)
                {
                    Validate("يجب اختيار القرية او المدينة للعميل", "اضافة فاتورة بيع", InfoBarSeverity.Error);
                    return;
                }
                customer = new()
                {
                    CustomerId = CustomerId,
                    CustomerName = CustomerName,
                    Phone1 = PhoneNumber1,
                    Phone2 = PhoneNumber2,
                    Address1 = Address1,
                    Address2 = Address2,
                    NationalCardId = NationalId,
                    Notes = Notes,
                    VillageId = Village.VillageId,
                    Village = Village,
                };
                Customer = customer;
            }
            else
            {
                if (Customer is null || Customer.CustomerId == Guid.Empty)
                {
                    if (SearchCustomer is null || SearchCustomer.CustomerId == Guid.Empty)
                    {
                        Validate("يجب اختيار عميل", "اضافة فاتورة بيع", InfoBarSeverity.Error);
                        return;
                    }
                    Customer = new CustomerModel
                    {
                        CustomerId = SearchCustomer.CustomerId,
                        CustomerName = SearchCustomer.CustomerName
                    };
                }
            }

            SaleModel? saleOrder = new()
            {
                Customer = Customer,
                OrderDate = OrderDate,
                TotalPrice = TotalPrice,
                TotalDiscount = TotalDiscount,
                TotalPayed = TotalPayed,
                TotalRemaining = TotalRemaining,
                InstallmentValue = InstallmentValue,
                InstallmentPeriodInMonths = NumOfInstallmentByMonths,
                EndOfInstallmentDate = EndOfInstallmentDate,
                OrderDetails = [.. OrderDetails],
                EmployeeId = Employee.EmployeeId,
                InvoiceType = InvoceType,
                SalesTeam = [.. TeamEmployees.Select(x => x.EmployeeId)]
            };

            Result<SaleModel>? result = await unitOfWork.Service<SaleModel>().AddAsync(saleController, saleOrder);
            if (result.Succeeded)
            {
                Validate(result.Message, "Success", InfoBarSeverity.Success);
                return;
            }
            Validate(result.Message, "Error", InfoBarSeverity.Error);
        }
    }

    [RelayCommand]
    public async Task UpdateOrder()
    {
        ValidateAllProperties();
        if (HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "تعديل فاتورة بيع", InfoBarSeverity.Error);
            return;
        }

        if (SearchedOrder is null || SearchedOrder.OrderId == Guid.Empty)
        {
            Validate("يجب اختيار فاتورة للتعديل!!!", "تعديل فاتورة بيع", InfoBarSeverity.Error);
            return;
        }

        if (OrderDetails.Count <= 0)
        {
            Validate("يجب اضافة اصناف اولا", "تعديل فاتورة بيع", InfoBarSeverity.Error);
            return;
        }

        if (IsNewCustomer && (Village is null || Village.VillageId == Guid.Empty))
        {
            Validate("يجب اضافة القرية او المدينة للعميل", "تعديل فاتورة بيع", InfoBarSeverity.Error);
            return;

        }

        if (InvoceType == 0 && TotalRemaining > 0)
        {
            Validate("لايجب ان يكون هناك باقي في فاتورة كاش...", "تعديل فاتورة بيع", InfoBarSeverity.Error);
            return;
        }

        if (Customer is null || Customer.CustomerId == Guid.Empty)
        {
            Validate("يجب اختيار عميل اولا", "تعديل فاتورة بيع", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد تعديل فاتورة المبيعات للعميل {Customer!.CustomerName}؟",
            Title = "اضافة مبيعات",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if (!cmd.HasFlag(ContentDialogResult.Primary)) return;

        if (InvoceType == 1)
        {
            SaleModel? saleOrder = new()
            {
                OrderId = SearchedOrder.OrderId,
                Customer = Customer,
                OrderDate = OrderDate,
                TotalPrice = TotalPrice,
                TotalDiscount = TotalDiscount,
                TotalPayed = TotalPayed,
                TotalRemaining = TotalRemaining,
                InstallmentValue = InstallmentValue,
                InstallmentPeriodInMonths = NumOfInstallmentByMonths,
                EndOfInstallmentDate = EndOfInstallmentDate,
                OrderDetails = [.. OrderDetails],
                EmployeeId = Employee.EmployeeId,
                InvoiceType = InvoceType,
            };
            List<Guid> listTeam = [];
            if (TeamEmployees.Count > 0)
            {
                foreach (var employee in TeamEmployees)
                    listTeam.Add(employee.EmployeeId);
                saleOrder.SalesTeam = [.. listTeam];
            }

            Result<SaleModel>? result = await unitOfWork.Service<SaleModel>().UpdateAsync($"{saleController}/installmentUpdate", saleOrder);
            if (result.Succeeded)
            {
                Validate(result.Message, "Success", InfoBarSeverity.Success);
                return;
            }
            Validate(result.Message, "Error", InfoBarSeverity.Error);
        }
        else
        {
            SaleModel? saleOrder = new()
            {
                OrderId = SearchedOrder.OrderId,
                Customer = Customer,
                OrderDate = OrderDate,
                TotalPrice = TotalPrice,
                TotalDiscount = TotalDiscount,
                TotalPayed = TotalPayed,
                TotalRemaining = TotalRemaining,
                OrderDetails = [.. OrderDetails],
                EmployeeId = Employee.EmployeeId,
                InvoiceType = InvoceType,
            };

            for (int i = 0; i < TeamEmployees.Count; i++)
                saleOrder.SalesTeam[i] = TeamEmployees[i].EmployeeId;

            Result<SaleModel>? result = await unitOfWork.Service<SaleModel>().UpdateAsync($"{saleController}/CashUpdate", saleOrder);
            if (result.Succeeded)
            {
                Validate(result.Message, "Success", InfoBarSeverity.Success);
                return;
            }
            Validate(result.Message, "Error", InfoBarSeverity.Error);

        }
    }

    [RelayCommand]
    public void InvoiceTypeSelect()
    {
        InvoceType = 1;
    }
    //private methods
    private async Task<ObservableCollection<CustomerModel>> GetCustomersAsync()
    {
        Result<List<CustomerModel>>? result = await unitOfWork.Service<CustomerModel>().GetAllAsync($"{customerController}/getCustomersLite");
        if (!result.Succeeded)
        {
            Validate("فشل في جلب بيانات العملاء", "Error", InfoBarSeverity.Error);
            return [];
        }
        return new ObservableCollection<CustomerModel>(result.Data.OrderBy(x => x.CustomerName));
    }

    private List<CustomerLiteModel> GetCustomersLite()
    {
        List<CustomerLiteModel>? custs = [.. Customers
            .Select(c =>
            new CustomerLiteModel
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
            })
            .OrderBy(c => c.CustomerName)];
        return custs;
    }

    private async Task<ObservableCollection<GovernorateModel>> GetGovernorateAsync()
    {
        Result<List<GovernorateModel>>? governorates = await unitOfWork.Service<GovernorateModel>().GetAllAsync($"{cityController}/GetAlGovernorates");
        ObservableCollection<GovernorateModel>? allGoverns = new ObservableCollection<GovernorateModel>(governorates.Data);

        Result<List<CityModel>>? result = await unitOfWork.Service<CityModel>()
    .GetAllAsync($"{cityController}/GetAll");
        AllCities = new ObservableCollection<CityModel>(result.Data);

        Result<List<VillageModel>>? vill = await unitOfWork.Service<VillageModel>()
    .GetAllAsync($"{villagController}/GetAll");
        AllVillages = new ObservableCollection<VillageModel>(vill.Data);
        return allGoverns;
    }

    private async Task<ObservableCollection<EmployeeLiteModel>> GetEmployeeModelsAsync()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallLite");
        if (!result.Succeeded)
        {
            Validate("فشل في جلب بيانات العملاء", "Error", InfoBarSeverity.Error);
            return [];
        }
        return new ObservableCollection<EmployeeLiteModel>(result.Data.OrderBy(x => x.EmployeeName));
    }

    private async Task<ObservableCollection<ProductLite>> GetProductsModelsAsync()
    {
        var result = await unitOfWork.Service<ProductLite>().GetAllAsync($"{ProductController}/LiteProducts");
        if (!result.Succeeded)
        {
            Validate("فشل في جلب بيانات الاصناف", "Error", InfoBarSeverity.Error);
            return [];
        }
        return new ObservableCollection<ProductLite>(result.Data.OrderBy(x => x.ProductName));
    }

    [RelayCommand]
    public void FillCustomer()
    {
        if (Customer != null)
        {
            CustomerName = Customer.CustomerName;
        }
    }

    [RelayCommand]
    public void OnCheckChanged(bool check)
    {
        if (check)
        {
            Customer = new();
        }
    }

    [RelayCommand]
    public void GetCities()
    {
        if (Governorate is null) return;
        if (Governorate.GovernorateId > Guid.Empty)
        {
            IEnumerable<CityModel>? cities = AllCities
                .Where(x => x.GovernorateId == Governorate.GovernorateId)
                .OrderBy(x => x.ArabicName);
            CityList = new ObservableCollection<CityModel>(cities);
        }
    }

    [RelayCommand]
    public void GetVIllages()
    {
        if (City is null) return;
        if (City.CityId > Guid.Empty)
        {
            var villages = AllVillages
            .Where(x => x.CityId == City.CityId)
            .OrderBy(x => x.ArabicName);
            VillageList = new ObservableCollection<VillageModel>(villages);
        }
    }

    [RelayCommand]
    public async Task GetOrders()
    {
        if (SearchCustomer is null || SearchCustomer.CustomerId == Guid.Empty)
        {
            Validate("يجب اختيار عميل للبحث", "بحث عن مبيعات عميل", InfoBarSeverity.Error);
            return;
        }

        Result<List<CustomSaleOrderModel>>? orders = await unitOfWork.Service<CustomSaleOrderModel>()
            .GetAllAsync($"{saleController}/GetSalesByCustomer/{SearchCustomer.CustomerId}");
        if (orders.Succeeded)
        {
            SearchedOrderList = [.. orders.Data];
        }
        var balance = await unitOfWork.Service<CustomerInstallmentLiteModel>()
            .GetByIdAsync($"{installmentController}/GetCustomerById/{SearchCustomer.CustomerId}");
        if (balance.Succeeded)
        {
            var data = balance.Data;
            Balance = data.Balance;
            VillageName = data.Villagename;
            CityName = data.CityName;
            BillsCount = SearchedOrderList.Count;
        }

    }

    [RelayCommand]
    public void FillOrder()
    {
        if (SearchedOrder is null || SearchedOrder.OrderId == Guid.Empty) return;

        IsNewCustomer = false;
        Customer = Customers.FirstOrDefault(x => x.CustomerId == SearchedOrder.CustomerLite.CustomerId);
        CustomerName = Customer.CustomerName;
        OrderDate = SearchedOrder.OrderDate;
        InvoceType = SearchedOrder.InvoiceType;
        IsReturned = SearchedOrder.IsReturned;
        if (InvoceType == 1)
        {
            InstallmentValue = SearchedOrder.InstallmentValue;
            NumOfInstallmentByMonths = SearchedOrder.InstallmentPeriodInMonths;
            EndOfInstallmentDate = SearchedOrder.EndOfInstallmentDate;
        }

        Employee = Employees.Single(x => x.EmployeeId == SearchedOrder.EmployeeLite.EmployeeId);

        var team = SearchedOrder.SalesTeam != null ? SearchedOrder.SalesTeam
            .Select(s => new EmployeeLiteModel()
            {
                EmployeeId = s.EmployeeId,
                EmployeeName = s.SaleName ?? ""
            }) : [];
        TeamEmployees = new ObservableCollection<EmployeeLiteModel>(team);
        //OrderDetails = new ObservableCollection<OrderDetailsModel>(SearchedOrder.OrderDetails ?? []);
        OrderDetails.Clear();
        OrderDetail = new();
        SearchedOrder.OrderDetails.ToList().ForEach(e =>
        {
            Product = Products.Single(x => x.ProductId == e.ProductId);
            Product.ProductId = e.ProductId;
            Product.ProductName = e.ProductName;
            Quantity = e.Quantity;
            Price = e.Price;
            Discount = e.Discount;
            AddOrderDetails();
        }
        );
        TotalPrice = SearchedOrder.TotalPrice;
        TotalDiscount = SearchedOrder.TotalDiscount;
        TotalPayed = SearchedOrder.TotalPayed;
        TotalRemaining = SearchedOrder.TotalRemaining;
    }

}
