using Microsoft.Extensions.Logging;
using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class CustomerViewModel(
    IUnitOfWork unitOfWork,
    IContentDialogService dialogService,
    ILogger<CustomerViewModel> logger,
    IOptions<ClientUser> user,
    AreasList areasList) : BaseValidator
{
    const string customerController = "Customer";

    [ObservableProperty] int _customerId;

    [ObservableProperty]
    [MaxLength(100)]
    string _customerName = string.Empty;

    [ObservableProperty]
    [Phone]
    string _phoneNumber1 = string.Empty;

    [ObservableProperty]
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

    [ObservableProperty] bool _isBlackList = false;

    [ObservableProperty] bool _hasProplem = false;

    [ObservableProperty] ObservableCollection<CustomerModel> _customers = [];
    [ObservableProperty] CustomerModel _customer = new();

    [ObservableProperty] VillageLiteModel _village = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _villageList = [];

    [ObservableProperty] CityModel _city = new();
    [ObservableProperty] ObservableCollection<CityModel> _cityList = [];

    [ObservableProperty] GovernorateModel _governorate = new();
    [ObservableProperty] GovernorateModel _governorateSearch = new();
    [ObservableProperty] ObservableCollection<GovernorateModel> _governorateList = [];

    //Search ************************************
    [ObservableProperty] VillageLiteModel _searchVillage = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _villageCollection = [];
    [ObservableProperty] ObservableCollection<VillageLiteModel> _allVillages = [];

    [ObservableProperty] CityModel _searchCity = new();
    [ObservableProperty] ObservableCollection<CityModel> _citiesCOllection = [];



    //************************************
    [RelayCommand]
    public async Task SatartUp()
    {
        GovernorateList = new ObservableCollection<GovernorateModel>(await areasList.GetGovernoratesAsync());
        await AllVillage();
    }

    [RelayCommand]
    public async Task Add()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }

        if(Village is null || Village.VillageId == Guid.Empty) return;

        var exist = Customers.Where(x => x.CustomerName == CustomerName && x.VillageId == Village.VillageId).Any();
        if(exist)
        {
            Validate("هذا العميل مسجل مسبقا!!!", "Error", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد اضافة العميل {CustomerName} ؟",
            Title = "اضافة  عميل",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if(!cmd.HasFlag(ContentDialogResult.Primary))
            return;

        CustomerModel newCust = new()
        {
            CustomerName = CustomerName,
            Phone1 = PhoneNumber1,
            Phone2 = PhoneNumber2,
            Address1 = Address1,
            Address2 = Address2,
            NationalCardId = NationalId,
            Notes = Notes,
            VillageId = Village.VillageId,
        };

        Result<CustomerModel>? response = await unitOfWork.Service<CustomerModel>().AddAsync(customerController, newCust);
        if(response.Succeeded)
        {
            Customers.Add(response.Data);
            Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
            logger.LogInformation("Cusutmer {custName} Has been added By {user}", CustomerName, user.Value.UserName);
        } else
        {
            Validate(response.Message, "Error", InfoBarSeverity.Error);
            logger.LogError("Error when add customer \nError=>{err}", response.Message);
        }

    }

    [RelayCommand]
    public async Task Update()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }

        if(Village is null || Village.VillageId == Guid.Empty || Customer is null || Customer.CustomerId == Guid.Empty) return;

        var exist = Customer is not null && Customer.CustomerId != Guid.Empty;
        if(!exist)
        {
            Validate("لم يتم العثور على العميل", "Error", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد تعديل العميل {CustomerName} ؟",
            Title = "تعديل  عميل",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if(!cmd.HasFlag(ContentDialogResult.Primary))
            return;

        CustomerModel UpdetedCust = new()
        {
            CustomerId = Customer.CustomerId,
            CustomerName = CustomerName,
            Phone1 = PhoneNumber1,
            Phone2 = PhoneNumber2,
            Address1 = Address1,
            Address2 = Address2,
            NationalCardId = NationalId,
            Notes = Notes,
            IsBlackList = IsBlackList,
            IsProplem = HasProplem,
            VillageId = Village.VillageId,

        };

        Result<CustomerModel>? response = await unitOfWork.Service<CustomerModel>().UpdateAsync(customerController, UpdetedCust);
        if(response.Succeeded)
        {
            await GetByVillage();
            Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
        } else
            Validate(response.Message, "Error", InfoBarSeverity.Error);


    }

    [RelayCommand]
    public async Task GetByVillage()
    {
        if(SearchVillage is null || SearchVillage.VillageId == Guid.Empty) return;
        Result<List<CustomerModel>>? result = await unitOfWork.Service<CustomerModel>().GetAllAsync($"{customerController}/{SearchVillage.VillageId}");
        if(result.Succeeded)
            Customers = new ObservableCollection<CustomerModel>([.. result.Data.OrderBy(c => c.CustomerName)]);
    }

    [RelayCommand]
    public async Task GetCities()
    {
        if(Governorate is null) return;
        if(Governorate.GovernorateId != Guid.Empty)
        {
            List<CityModel>? cities = await areasList.GetCities();
            CityList = new ObservableCollection<CityModel>(cities.Where(x => x.GovernorateId == Governorate.GovernorateId));
        }
    }

    [RelayCommand]
    public async Task GetVIllages()
    {
        if(City is null) return;
        if(City.CityId != Guid.Empty)
        {
            List<VillageLiteModel>? villages = await areasList.GetAllLiteVillages();

            VillageList = new ObservableCollection<VillageLiteModel>(villages.Where(x => x.CityId == City.CityId));
        }
    }

    [RelayCommand]
    public async Task GetSearchedCities()
    {
        if(GovernorateSearch is null) return;
        if(GovernorateSearch.GovernorateId != Guid.Empty)
        {
            List<CityModel>? cities = await areasList.GetCities();
            CitiesCOllection = new ObservableCollection<CityModel>(cities.Where(x => x.GovernorateId == GovernorateSearch.GovernorateId));
        }
    }

    [RelayCommand]
    public async Task GetSearchedVIllages()
    {
        if(SearchCity is null) return;
        if(SearchCity.CityId != Guid.Empty)
        {
            var villages = await areasList.GetAllLiteVillages();
            VillageCollection = new ObservableCollection<VillageLiteModel>(villages.Where(x => x.CityId == SearchCity.CityId));
        }
    }


    [RelayCommand]
    public void FillTexts()
    {
        if(Customer is null || Customer.CustomerId == Guid.Empty) return;

        CustomerName = Customer.CustomerName;
        PhoneNumber1 = Customer.Phone1 ?? "";
        PhoneNumber2 = Customer.Phone2 ?? "";
        Address1 = Customer.Address1 ?? "";
        Address2 = Customer.Address2 ?? "";
        NationalId = Customer.NationalCardId;
        Notes = Customer.Notes ?? "";
        IsBlackList = Customer.IsBlackList ?? false;
        HasProplem = Customer.IsProplem ?? false;
        Village = AllVillages.FirstOrDefault(x => x.VillageId == Customer.VillageId);
        var vlist = AllVillages.Where(x => x.CityId == Village.CityId);
        VillageList = new ObservableCollection<VillageLiteModel>(vlist);
        City = CityList.FirstOrDefault(x => x.CityId == Village.CityId);
    }

    [RelayCommand]
    public async Task AllVillage()
    {
        List<VillageLiteModel>? all = await areasList.GetAllLiteVillages();
        AllVillages = new ObservableCollection<VillageLiteModel>(all.OrderBy(v => v.VillageName));

    }
}


