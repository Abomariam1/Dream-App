using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class InstallmentViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService, AreasList areasList) : BaseValidator
{
    const string employeeController = "Employee";
    const string installmentController = "Installment";
    const string collectorVillageController = "CollectorVillage";
    const string customerController = "Customer";

    [ObservableProperty] ObservableCollection<CustomerInstallmentBalanceModel> _customers = [];
    [ObservableProperty] CustomerInstallmentBalanceModel _customer = new();
    [ObservableProperty] ObservableCollection<ProductInstalmentModel> _customerProductInstallments = [];
    [ObservableProperty] ProductInstalmentModel _customerProductInstallment = new();

    [ObservableProperty] ObservableCollection<CustomerLiteModel> _customerLites = [];
    [ObservableProperty] CustomerLiteModel _customerLite = new();
    [ObservableProperty] ObservableCollection<CustomerLiteModel> _searchedCustomers = [];
    [ObservableProperty] InstallmentModel _customerInstallment = new();
    [ObservableProperty] ObservableCollection<InstallmentModel> _customerInstallments = [];

    [ObservableProperty] string _customerName = string.Empty;
    [ObservableProperty] string _customerPhone = string.Empty;
    [ObservableProperty] DateTime _InstallmentDate = DateTime.Now;
    [ObservableProperty] decimal _value;
    [ObservableProperty] string _note = string.Empty;
    [ObservableProperty] EmployeeLiteModel _employee = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _employees = [];
    //*********************
    [ObservableProperty] bool _radioChecked = true;
    [ObservableProperty] bool _employeeEnable = false;


    [ObservableProperty] EmployeeLiteModel _Collector = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _collectors = [];

    [ObservableProperty] VillageLiteModel _village = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _villages = [];

    [ObservableProperty] ObservableCollection<VillageLiteModel> _allVillages = [];
    //*************************

    [RelayCommand]
    public async Task StartUp()
    {
        await GetEmployees();
        await GetAllVillages();
        await GetCustmers();
        Villages = AllVillages;
    }

    [RelayCommand]
    public async Task GetEmployees()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallLite");
        if (result.Succeeded)
        {
            Employees = new ObservableCollection<EmployeeLiteModel>(result.Data);
            var list = Employees.Where(x => x.DepartmentId == Guid.Parse("00000000-0000-0000-0000-000000000006")).ToList();
            Collectors = new ObservableCollection<EmployeeLiteModel>(list);
        }
        else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }

    public async Task GetCustmers()
    {
        Result<List<CustomerLiteModel>>? result = await unitOfWork.Service<CustomerLiteModel>().GetAllAsync($"{customerController}/getallLite");
        if (!result.Succeeded)
        {
            Validate("فشل في جلب بيانات العملاء", "Error", InfoBarSeverity.Error);
        }
        CustomerLites = [.. result.Data.OrderBy(x => x.CustomerName)];

    }

    [RelayCommand]
    public async Task GetCustomersOnVellage()
    {
        if (Village is null || Village.VillageId == Guid.Empty)
        {
            Validate("يجب اخيار مدينة او قرية", "خطاء", InfoBarSeverity.Error);
            return;
        }

        Result<List<CustomerInstallmentBalanceModel>>? customers = await unitOfWork.Service<CustomerInstallmentBalanceModel>()
            .GetAllAsync($"{installmentController}/GetCustomerByVillage/{Village.VillageId}");


        if (customers.Succeeded)
        {
            CustomerInstallments.Clear();
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>(customers.Data.OrderBy(c => c.CustomerName));
        }
        else
            Validate(customers.Message, "خطاء", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task AddInstallment()
    {

        if (Customer is null || Customer.CustomerId == Guid.Empty) return;
        if (Employee is null || Employee.EmployeeId == Guid.Empty) return;
        if (CustomerProductInstallment is null || CustomerProductInstallment.Id == Guid.Empty) return;

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = $"هل تريد اضافة قسط الي العميل\n{Customer.CustomerName}؟",
            Title = "اضافة قسط",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if (!cmd.HasFlag(ContentDialogResult.Primary)) return;

        InstallmentModel inst = new()
        {
            ProductInstallmentId = CustomerProductInstallment.Id ?? Guid.Empty,
            PayedOn = InstallmentDate,
            Value = Value,
            Notes = Note,
            EmployeeId = Employee.EmployeeId
        };

        Result<InstallmentModel>? result = await unitOfWork.Service<InstallmentModel>()
            .AddAsync(installmentController, inst);
        if (result.Succeeded)
        {
            InstallmentModel added = result.Data;
            var newCustomer = Customers;
            int custIndex = newCustomer.IndexOf(Customer);
            added.EmployeeName = Employee.EmployeeName;
            Customers = newCustomer;
            Customers = [.. Customers];
            CustomerInstallments.Add(added);
            CustomerInstallments = new ObservableCollection<InstallmentModel>(CustomerInstallments.OrderByDescending(x => x.PayedOn));
            UpdateProductInstallmentList(CustomerProductInstallment.Id ?? Guid.Empty, added);
            Validate("تم اضافة القسط بنجاح", "اضافة قسط", InfoBarSeverity.Success);

        }
        else
            Validate(result.Message, "اضافة قسط", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task UpdateInstallment()
    {
        if (CustomerInstallment is null || CustomerInstallment.Id == Guid.Empty)
        {
            Validate("يجب اخيار قسط للتعديل", "تعديل قسط", InfoBarSeverity.Error);
            return;
        }

        //Customer ??= Customers.First(c => c.CustomerInstallmentId == CustomerInstallment.CustomerInstallmentId);

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = $"هل تريد تعديل قسط للعميل\n{Customer.CustomerName}\nبتاريخ {CustomerInstallment.PayedOn}؟",
            Title = "تعديل قسط",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if (!cmd.HasFlag(ContentDialogResult.Primary)) return;

        InstallmentModel installment = new()
        {
            Id = CustomerInstallment.Id ?? Guid.Empty,
            ProductInstallmentId = CustomerInstallment.ProductInstallmentId,
            PayedOn = InstallmentDate,
            Value = Value,
            Notes = Note,
            EmployeeId = Employee.EmployeeId,
        };

        Result<InstallmentModel>? result = await unitOfWork.Service<InstallmentModel>()
            .UpdateAsync($"{installmentController}", installment);

        if (result.Succeeded)
        {
            InstallmentModel updated = result.Data!;
            Customer.Balance += CustomerInstallment.Value - updated.Value;
            var index = CustomerProductInstallments.IndexOf(CustomerProductInstallment);

            CustomerProductInstallments.First(x => x.Id == CustomerInstallment.ProductInstallmentId)
                .Installments[CustomerInstallments.IndexOf(CustomerInstallment)] = updated;
            Validate(result.Message, "تعديل قسط", InfoBarSeverity.Success);
            return;
        }
        Validate(result.Message, "تعديل قسط", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task DeleteInstallment()
    {
        if (CustomerInstallment is null || CustomerInstallment.Id == Guid.Empty)
        {
            Validate("يجب اخيار قسط للحذف", "حذف قسط", InfoBarSeverity.Error);
            return;
        }
        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = $"هل تريد حذف قسط من العميل\n{Customer.CustomerName}\nبتاريخ {CustomerInstallment.PayedOn}؟",
            Title = "حذف قسط",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if (!cmd.HasFlag(ContentDialogResult.Primary)) return;

        Result<int>? deleted = await unitOfWork.Service<InstallmentModel>()
            .DeleteAsync($"{installmentController}/{CustomerInstallment.Id}");

        if (deleted.Succeeded)
        {
            Customers.Single(x => x.Id == Customer.Id)
                .Balance += CustomerInstallment.Value;
            Customer.ProductInstallments.First(x => x.Id == CustomerInstallment.ProductInstallmentId)
                .Balance += CustomerInstallment.Value;
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>(Customers);
            await GetCustomerInstallments();
            Validate(deleted.Message, "تم حذف قسط بنجاح", InfoBarSeverity.Success);
        }
    }

    [RelayCommand]
    public async Task GetCustomerInstallments()
    {
        if (Customer is null || Customer.Id == Guid.Empty)
            return;

        var productinstallment = Customer.ProductInstallments;
        CustomerInstallments = [.. productinstallment.SelectMany((x, c) => x.Installments)];

        CustomerLite = new()
        {
            CustomerId = Customer.CustomerId,
            CustomerName = Customer.CustomerName
        };
        CustomerName = CustomerLite.CustomerName;
    }

    [RelayCommand]
    public void FillTexts()
    {
        if (CustomerInstallment is null) return;
        InstallmentDate = CustomerInstallment.PayedOn;
        Value = CustomerInstallment.Value;
        Note = CustomerInstallment.Notes;
        Employee = Employees.First(x => x.EmployeeId == CustomerInstallment.EmployeeId);
        CustomerName = Customer.CustomerName;
    }

    [RelayCommand]
    public async Task GetByCustomer()
    {
        if (CustomerLite is null || CustomerLite.CustomerId == Guid.Empty)
        {
            Validate("لا يوجد عميل بهذا الاسم", "خطاء", InfoBarSeverity.Error);
            return;
        }

        Result<List<CustomerInstallmentBalanceModel>>? customers = await unitOfWork.Service<CustomerInstallmentBalanceModel>()
            .GetAllAsync($"{installmentController}/GetByCustomer/{CustomerLite.CustomerId}");

        if (customers.Succeeded)
        {
            CustomerInstallments.Clear();
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>
                (customers.Data.OrderBy(c => c.CustomerName));
        }
        else
            Validate(customers.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task GetByPhone()
    {
        Result<List<CustomerInstallmentBalanceModel>>? customers = await unitOfWork.Service<CustomerInstallmentBalanceModel>()
            .GetAllAsync($"{installmentController}/GetByPhone/{CustomerPhone}");

        if (customers.Succeeded)
        {
            CustomerInstallments.Clear();
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>(customers.Data.OrderBy(c => c.CustomerName));
        }
        else
            Validate(customers.Message, "خطاء", InfoBarSeverity.Error);

    }

    private async Task GetAllVillages()
    {
        List<VillageLiteModel>? vellagies = await areasList.GetAllLiteVillages();
        AllVillages = new ObservableCollection<VillageLiteModel>(vellagies);
    }
    private void UpdateProductInstallmentList(Guid id, InstallmentModel added) =>
        Customer.ProductInstallments.First(x => x.Id == id).Installments.Add(added);

}

