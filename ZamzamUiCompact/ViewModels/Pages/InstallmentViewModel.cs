using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class InstallmentViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService, AreasList areasList) : BaseValidator
{
    const string employeeController = "Employee";
    const string installmentController = "Installment";
    const string collectorVillageController = "CollectorVillage";
    const string customerController = "Customer";

    [ObservableProperty] ObservableCollection<CustomerInstallmentBalanceModel> _customers = [];
    [ObservableProperty] CustomerInstallmentBalanceModel _customer = new();

    [ObservableProperty] ObservableCollection<CustomerLiteModel> _customerLites = [];
    [ObservableProperty] CustomerLiteModel _customerLite = new();
    [ObservableProperty] ObservableCollection<CustomerLiteModel> _searchedCustomers = [];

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

    // Clip board
    [ObservableProperty] InstallmentClipBoard _clipBoard = new();
    [ObservableProperty] ObservableCollection<InstallmentClipBoard> _clips = [];

    //*************************************
    [ObservableProperty] InstallmentDailyModel _installment = new();
    [ObservableProperty] ObservableCollection<InstallmentDailyModel> _installments = [];

    [ObservableProperty] InstallmentModel _customerInstallment = new();
    [ObservableProperty] ObservableCollection<InstallmentModel> _customerInstallments = [];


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
        if(result.Succeeded)
        {
            Employees = new ObservableCollection<EmployeeLiteModel>(result.Data);
            var list = Employees.Where(x => x.DepartmentId == 6).ToList();
            Collectors = new ObservableCollection<EmployeeLiteModel>(list);
        } else
            Validate(result.Message, "Error", InfoBarSeverity.Error);
    }

    public async Task GetCustmers()
    {
        Result<List<CustomerLiteModel>>? result = await unitOfWork.Service<CustomerLiteModel>().GetAllAsync($"{customerController}/getCustomersLite");
        if(!result.Succeeded)
        {
            Validate("فشل في جلب بيانات العملاء", "Error", InfoBarSeverity.Error);
        }
        CustomerLites = [.. result.Data.OrderBy(x => x.CustomerName)];

    }

    [RelayCommand]
    public void AddClipBoard()
    {
        ClipBoard = new()
        {
            PayedOn = InstallmentDate.Date,
            Value = Value,
            Employee = Employee
        };
        Clips.Add(ClipBoard);
    }

    [RelayCommand]
    public void RemoveFromClipBoard()
    {
        if(ClipBoard != null)
            Clips.Remove(ClipBoard);
    }

    [RelayCommand]
    public void PastFromClipBoard()
    {
        if(ClipBoard != null)
        {
            InstallmentDate = ClipBoard.PayedOn;
            Value = ClipBoard.Value;

            Employee = ClipBoard.Employee;
        }
    }

    [RelayCommand]
    public async Task GetCustomersOnVellage()
    {
        if(Village is null || Village.VillageId <= 0)
        {
            Validate("يجب اخيار مدينة او قرية", "خطاء", InfoBarSeverity.Error);
            return;
        }

        Result<List<CustomerInstallmentBalanceModel>>? customers = await unitOfWork.Service<CustomerInstallmentBalanceModel>()
            .GetAllAsync($"{installmentController}/GetCustomerByVillage/{Village.VillageId}");

        if(customers.Succeeded)
        {
            CustomerInstallments.Clear();
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>(customers.Data.OrderBy(c => c.CustomerName));
        } else
            Validate(customers.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task AddInstallment()
    {

        if(Customer is null || Customer.CustomerId == 0) return;
        if(Employee is null || Employee.EmployeeId == 0) return;

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = $"هل تريد اضافة قسط الي العميل\n{Customer.CustomerName}؟",
            Title = "اضافة قسط",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        InstallmentModel inst = new()
        {
            CustomerInstallmentId = Customer.CustomerInstallmentId,
            PayedOn = InstallmentDate,
            Value = Value,
            Notes = Note,
            EmployeeId = Employee.EmployeeId
        };

        Result<InstallmentModel>? result = await unitOfWork.Service<InstallmentModel>()
            .AddAsync(installmentController, inst);
        if(result.Succeeded)
        {
            InstallmentModel added = result.Data;
            InstallmentDailyModel daily = new()
            {
                CustomerName = Customer.CustomerName,
                EmployeeName = Employee.EmployeeName,
                PayedOn = DateTime.Now,
                Value = added.Value,
                Notes = added.Notes,
            };
            Installments.Add(daily);
            var newCustomer = Customers;
            int custIndex = newCustomer.IndexOf(Customer);
            added.EmployeeName = Employee.EmployeeName;
            newCustomer[custIndex].InstallmentsDto.Add(added);
            Customers = newCustomer;
            CustomerInstallments = [.. newCustomer[custIndex].InstallmentsDto];

            Customers.Where(x => x.CustomerInstallmentId == added.CustomerInstallmentId)
                .First().Balance -= Value;
            Customers = [.. Customers];
            Validate("تم اضافة القسط بنجاح", "اضافة قسط", InfoBarSeverity.Success);

        } else
            Validate(result.Message, "اضافة قسط", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task UpdateInstallment()
    {
        if(CustomerInstallment is null || CustomerInstallment.InstallmentId == 0)
        {
            Validate("يجب اخيار قسط للتعديل", "تعديل قسط", InfoBarSeverity.Error);
            return;
        }

        Customer ??= Customers.First(c => c.CustomerInstallmentId == CustomerInstallment.CustomerInstallmentId);

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = $"هل تريد تعديل قسط للعميل\n{Customer.CustomerName}\nبتاريخ {CustomerInstallment.PayedOn}؟",
            Title = "تعديل قسط",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        InstallmentModel installment = new()
        {
            InstallmentId = CustomerInstallment.InstallmentId,
            CustomerInstallmentId = CustomerInstallment.CustomerInstallmentId,
            PayedOn = InstallmentDate,
            Value = Value,
            Notes = Note,
            EmployeeId = Employee.EmployeeId,

        };

        Result<InstallmentModel>? result = await unitOfWork.Service<InstallmentModel>()
            .UpdateAsync($"{installmentController}", installment);

        if(result.Succeeded)
        {
            InstallmentModel updated = result.Data;
            var custs = Customers.ToList();
            var cusIndex = custs.IndexOf(custs.FirstOrDefault(x => x.CustomerInstallmentId == updated.CustomerInstallmentId));
            custs[cusIndex].Balance -= (updated.Value - CustomerInstallment.Value);
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>(custs);
            Customer = Customers.First(x => x.CustomerInstallmentId == updated.CustomerInstallmentId);
            var instIndex = Customer.InstallmentsDto.IndexOf(updated);
            Customer.InstallmentsDto[instIndex] = updated;
            await GetCustomerInstallments();
            //CustomerInstallment = Customer.InstallmentsDto[instIndex];
            //CustomerInstallment.EmployeeName = Employee.EmployeeName;
            Validate(result.Message, "تعديل قسط", InfoBarSeverity.Success);
            return;
        }
        Validate(result.Message, "تعديل قسط", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task DeleteInstallment()
    {
        if(CustomerInstallment is null || CustomerInstallment.InstallmentId == 0)
            Validate("يجب اخيار قسط للحذف", "حذف قسط", InfoBarSeverity.Error);
        Customer ??= Customers
                .First(c => c.CustomerInstallmentId == CustomerInstallment.CustomerInstallmentId);

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = $"هل تريد حذف قسط من العميل\n{Customer.CustomerName}\nبتاريخ {CustomerInstallment.PayedOn}؟",
            Title = "حذف قسط",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        Result<int>? deleted = await unitOfWork.Service<InstallmentModel>()
            .DeleteAsync($"{installmentController}/{CustomerInstallment.InstallmentId}");

        if(deleted.Succeeded)
        {


            Customers.Single(x => x.CustomerInstallmentId == Customer.CustomerInstallmentId)
                .Balance += CustomerInstallment.Value;
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>(Customers);
            await GetCustomerInstallments();
            Validate(deleted.Message, "حذف قسط", InfoBarSeverity.Success);
            return;
        }
        Validate(deleted.Message, "تم حذف قسط بنجاح", InfoBarSeverity.Success);

    }

    [RelayCommand]
    public async Task GetCustomerInstallments()
    {
        if(Customer is null || Customer.CustomerId == 0)
            return;
        CustomerInstallments = [];
        CustomerInstallment = new();
        CustomerName = Customer.CustomerName;
        //CustomerInstallments = new ObservableCollection<InstallmentModel>(Customer.InstallmentsDto ?? []);
        var result = await unitOfWork.Service<InstallmentModel>()
            .GetAllAsync($"{installmentController}/GetCustomerPayments/{Customer.CustomerInstallmentId}");
        if(result.Succeeded)
        {
            CustomerInstallments = [.. result.Data];
        }
    }

    [RelayCommand]
    public void FillTexts()
    {
        if(CustomerInstallment is null) return;
        InstallmentDate = CustomerInstallment.PayedOn;
        Value = CustomerInstallment.Value;
        Note = CustomerInstallment.Notes;
        Employee = Employees.First(x => x.EmployeeId == CustomerInstallment.EmployeeId);
    }

    [RelayCommand]
    public async Task GetVillagesByCollector()
    {
        Result<List<CollectorVillageResponseModel>>? villages = await unitOfWork.Service<CollectorVillageResponseModel>()
            .GetAllAsync($"{collectorVillageController}/getbyCollector/{Collector.EmployeeId}");

        if(villages.Succeeded)
        {
            //Collectors.Clear();
            villages.Data.ForEach(x =>
            {
                Villages.Add(new VillageLiteModel
                {
                    VillageId = x.VillageId,
                    VillageName = x.VillageName,
                });
            });
        } else
            Validate(villages.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task GetByCustomer()
    {
        if(CustomerLite is null || CustomerLite.CustomerId <= 0)
        {
            Validate("لا يوجد عميل بهذا الاسم", "خطاء", InfoBarSeverity.Error);
            return;
        }

        Result<List<CustomerInstallmentBalanceModel>>? customers = await unitOfWork.Service<CustomerInstallmentBalanceModel>()
            .GetAllAsync($"{installmentController}/GetByCustomer/{CustomerLite.CustomerId}");

        if(customers.Succeeded)
        {
            CustomerInstallments.Clear();
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>
                (customers.Data.OrderBy(c => c.CustomerName));
        } else
            Validate(customers.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task GetByPhone()
    {
        Result<List<CustomerInstallmentBalanceModel>>? customers = await unitOfWork.Service<CustomerInstallmentBalanceModel>()
            .GetAllAsync($"{installmentController}/GetByPhone/{CustomerPhone}");

        if(customers.Succeeded)
        {
            CustomerInstallments.Clear();
            Customers = new ObservableCollection<CustomerInstallmentBalanceModel>(customers.Data.OrderBy(c => c.CustomerName));
        } else
            Validate(customers.Message, "خطاء", InfoBarSeverity.Error);

    }

    private async Task GetAllVillages()
    {
        List<VillageLiteModel>? vellagies = await areasList.GetAllLiteVillages();
        AllVillages = new ObservableCollection<VillageLiteModel>(vellagies);
    }



}

