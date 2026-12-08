using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class CollectorVillageViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    const string employeeController = "Employee";
    const string villagController = "Village";
    const string collectorVillageController = "CollectorVillage";

    [ObservableProperty] EmployeeLiteModel _Collector = new();
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _collectors = [];

    [ObservableProperty] VillageLiteModel _collectorVillage = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _collectorVillageList = [];

    [ObservableProperty] VillageLiteModel _defaultVillage = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _defaultVillageList = [];

    [ObservableProperty] VillageLiteModel _searchVillage = new();
    [ObservableProperty] ObservableCollection<VillageLiteModel> _searchVillageList = [];

    [ObservableProperty] EmployeeLiteModel _searchedCollector = new();

    [ObservableProperty] bool _buttonAddEnabled = true;
    [ObservableProperty] bool _buttonRemoveEnabled = true;
    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _searchedCollectors = [];

    [RelayCommand]
    public async Task StartUp()
    {
        await GetCollectors();
        await GetAllVillage();
        await GetDefaultVillages();
    }

    [RelayCommand]
    public async Task GetCollectors()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallCollectors");
        Collectors = [.. result.Data.OrderBy(o => o.EmployeeName)];
    }

    [RelayCommand]
    public async Task GetAllVillage()
    {
        Result<List<VillageLiteModel>>? villages = await unitOfWork.Service<VillageLiteModel>().GetAllAsync($"{villagController}/GetAllLite");
        if (villages.Succeeded)
            SearchVillageList = [.. villages.Data.OrderBy(v => v.VillageName)];
        else
            Validate(villages.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task GetDefaultVillages()
    {
        Result<List<CollectorVillageResponseModel>>? villages = await unitOfWork.Service<CollectorVillageResponseModel>()
            .GetAllAsync($"{collectorVillageController}/getDefaultList");
        if (villages.Succeeded)
        {
            DefaultVillageList.Clear();
            List<CollectorVillageResponseModel>? result = [.. villages.Data.OrderBy(v => v.VillageName)];
            result.ForEach(x =>
            {
                DefaultVillageList.Add(new VillageLiteModel
                {
                    VillageId = x.VillageId,
                    VillageName = x.VillageName,
                    CustomerCount = x.CustomerCount,
                    TotalBalance = x.TotalBalance
                });
            });

        }
        else
            Validate(villages.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task GetVillagesByCollector()
    {
        if (Collector == null || Collector.EmployeeId == Guid.Empty)
        {
            Validate("يجب اختيار محصل", "خطاء", InfoBarSeverity.Error);
            return;
        }
        Result<List<CollectorVillageResponseModel>>? villages = await unitOfWork.Service<CollectorVillageResponseModel>()
            .GetAllAsync($"{collectorVillageController}/getbyCollector/{Collector.EmployeeId}");

        if (villages.Succeeded)
        {
            CollectorVillageList.Clear();
            List<CollectorVillageResponseModel>? list = [.. villages.Data.OrderBy(v => v.VillageName)];
            list.ForEach(x =>
            {
                CollectorVillageList.Add(new VillageLiteModel
                {
                    VillageId = x.VillageId,
                    VillageName = x.VillageName,
                });
            });
            if (Collector == null || Collector.EmployeeName == "المحصل الافتراضي")
                ButtonRemoveEnabled = false;
            else
                ButtonRemoveEnabled = true;
        }
        else
            Validate(villages.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task AddTOCOllectorVillageList()
    {
        if (SearchVillage.VillageId == Guid.Empty)
        {
            Validate("يجب اختيار مدينة او قرية", "خطاء", InfoBarSeverity.Error);
            return;
        }
        if (Collector.EmployeeId == Guid.Empty)
        {
            Validate("يجب اختيار محصل", "خطاء", InfoBarSeverity.Error);
            return;
        }

        var exist = CollectorVillageList.Any(x => x.VillageId == SearchVillage.VillageId);
        if (exist)
        {
            DefaultVillageList.Remove(SearchVillage);
            Validate("تم اضافة المنطقة للمحصل من قبل", "خطاء", InfoBarSeverity.Error);
            return;

        }

        CollectorVillageModel model = new()
        {
            CollectorId = Collector.EmployeeId,
            VillageId = SearchVillage.VillageId,
        };
        Result<CollectorVillageModel>? result = await unitOfWork.Service<CollectorVillageModel>().AddAsync(collectorVillageController, model);
        if (result.Succeeded)
        {
            CollectorVillageList.Add(SearchVillage);
            DefaultVillageList.Remove(SearchVillage);
            Validate(result.Message, "تم بنجاح", InfoBarSeverity.Success);
            return;
        }
        Validate(result.Message, "خطاء", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task RemoveFromCOllectorVillageList()
    {
        if (CollectorVillage == null || CollectorVillage.VillageId == Guid.Empty)
        {
            Validate("برجاء اختيار المدينة للحذف", "خطاء", InfoBarSeverity.Error);
            return;
        }
        CollectorVillageModel model = new()
        {
            CollectorId = Collector.EmployeeId,
            VillageId = CollectorVillage.VillageId,
        };

        Result<CollectorVillageModel>? result = await unitOfWork.Service<CollectorVillageModel>().UpdateAsync(collectorVillageController, model);
        if (result.Succeeded)
        {
            CollectorVillageList.Remove(CollectorVillage);
            DefaultVillageList.Add(CollectorVillage);
            Validate(result.Message, "تم بنجاح", InfoBarSeverity.Success);
            return;
        }
        Validate(result.Message, "خطاء", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task SetDefaultToSearched()
    {
        SearchVillage = DefaultVillage;
        if (SearchVillage == null || SearchVillage.VillageId == Guid.Empty)
            return;
        Result<List<EmployeeLiteModel>>? collectors = await unitOfWork.Service<EmployeeLiteModel>()
            .GetAllAsync($"{collectorVillageController}/GetCollectorsByVIllage/{SearchVillage.VillageId}");

        SearchedCollectors.Clear();
        if (collectors.Succeeded)
            SearchedCollectors = new ObservableCollection<EmployeeLiteModel>(collectors.Data);
    }

    [RelayCommand]
    public async Task FillSearchedVillage()
    {
        if (SearchVillage is null || SearchVillage.VillageId == Guid.Empty) return;

        var result = await unitOfWork.Service<CollectorVillageResponseModel>()
            .GetByIdAsync($"{collectorVillageController}/GetCollectorByVIllage/{SearchVillage.VillageId}");

        if (result.Succeeded && result.Data.CollectorId == Guid.Empty)
        {
            Collector = Collectors.FirstOrDefault(x => x.EmployeeId == result.Data.CollectorId)!;
            CollectorVillage = SearchVillage;

        }
        else
        {
            Collector = Collectors.FirstOrDefault(x => x.EmployeeName == "المحصل الافتراضي")!;
            CollectorVillage = SearchVillage;
            await RemoveFromCOllectorVillageList();
        }

    }
}

