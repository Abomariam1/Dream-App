namespace ZamzamUiCompact.ViewModels.Pages;

public partial class VillageViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : BaseValidator
{
    const string villagController = "Village";
    const string cityController = "City";

    #region Village Properities
    [ObservableProperty] int _villageId;

    [Required]
    [MaxLength(100)]
    [MinLength(2)]
    [ObservableProperty] string _villageArabicName = string.Empty;

    [Required]
    [MaxLength(100)]
    [MinLength(2)]
    [ObservableProperty] string _villageEnglishName = string.Empty;

    [ObservableProperty] int _villagePopulation; // التعداد السكاني
    [ObservableProperty] int _postalCode; // الرمز البريدي

    [ObservableProperty] decimal _villageArea; // مساحة المنطقة بالكيلو متر مربع
    [ObservableProperty] string _VillageAddress = string.Empty;

    [MaxLength(250)]
    [ObservableProperty] string _VillageLocation = string.Empty;
    #endregion

    [ObservableProperty] VillageModel _village = new();
    [ObservableProperty] ObservableCollection<VillageModel> _villagesList = [];

    [ObservableProperty] VillageModel _searchVillage = new();
    [ObservableProperty] ObservableCollection<VillageModel> _searchVillageList = [];
    [ObservableProperty] ObservableCollection<CityModel> _allCities = [];

    [ObservableProperty] CityModel _city = new();
    [ObservableProperty] ObservableCollection<CityModel> _citesList = [];

    [ObservableProperty] GovernorateModel _governorate = new();
    [ObservableProperty] ObservableCollection<GovernorateModel> _governoratesList = [];

    [RelayCommand]
    public async Task AddVillage()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        var exist = VillagesList.Where(x => x.ArabicName == VillageArabicName).Any();
        if(exist)
        {
            Validate("هذه المنطقة مسجلة من قبل", "Error", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد اضافة قرية او مدينة جديدة ؟",
            Title = "اضافة  قرية او مدينة",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        VillageModel village = new()
        {
            ArabicName = VillageArabicName,
            EnglishName = VillageEnglishName,
            Population = VillagePopulation,
            PostalCode = PostalCode,
            Area = VillageArea,
            Location = VillageLocation,
            CityId = City.CityId,
        };
        Result<VillageModel>? response = await unitOfWork.Service<VillageModel>().AddAsync(villagController, village);
        if(response.Succeeded)
        {
            Village = response.Data;
            VillagesList.Add(Village);
            Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
        } else
            Validate(response.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public async Task UpdateVillage()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }

        if(Village is null || City is null)
        {
            Message = "يجب اختيار منطقة للتعديل";
            return;
        }
        if(City == null || City.CityId == Guid.Empty) return;

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد تعديل القرية او المدينة ؟",
            Title = "تعديل قرية او مدينة",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        VillageModel? toUpdate = new()
        {
            VillageId = Village.VillageId,
            ArabicName = VillageArabicName,
            EnglishName = VillageEnglishName,
            PostalCode = Village.PostalCode,
            Population = VillagePopulation,
            Area = VillageArea,
            Location = VillageLocation,
            CityId = City.CityId,
        };
        Result<VillageModel>? response = await unitOfWork.Service<VillageModel>().UpdateAsync(villagController, toUpdate);
        if(response.Succeeded)
        {
            Village = response.Data;
            int index = VillagesList.IndexOf(VillagesList.SingleOrDefault(x => x.VillageId == Village.VillageId)!);
            if(index >= 0)
            {
                VillagesList[index] = Village;
            }
            Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
        } else
        {
            Validate(response.Message, "Error", InfoBarSeverity.Error);
        }
    }

    [RelayCommand]
    public async Task DeleteVillage()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد حذف القرية او المدينة ؟",
            Title = "حذف  قرية او مدينة",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        if(Village.VillageId != Guid.Empty)
        {
            Result<int>? response = await unitOfWork.Service<VillageModel>().DeleteAsync($"{villagController}/{Village.VillageId}");
            if(response.Succeeded)
            {
                VillagesList.Remove(Village);
                SearchVillageList.Remove(Village);
                Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
            } else
                Validate(response.Message, "Error", InfoBarSeverity.Error);
        } else
            Validate("يجب اختيار المنطقة اولا", "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public void FillText()
    {
        if(Village is null) return;
        VillageArabicName = Village.ArabicName;
        VillageEnglishName = Village.EnglishName;
        PostalCode = Village.PostalCode;
        VillagePopulation = Village.Population;
        VillageArea = Village.Area;
        VillageLocation = Village.Location ?? "";
    }

    [RelayCommand]
    public async Task Startup()
    {
        if(SearchVillageList.Count > 0) return;
        await GetGovernorates();
        await GetAllCities();
        await GetAllVillage();
    }

    private async Task GetGovernorates()
    {
        Result<List<GovernorateModel>>? governorates = await unitOfWork.Service<GovernorateModel>().GetAllAsync($"{cityController}/GetAlGovernorates");
        GovernoratesList = new ObservableCollection<GovernorateModel>(governorates.Data);
    }


    [RelayCommand]
    public void GetCitiesByGoverorateId()
    {
        if(Governorate is null || Governorate.GovernorateId == Guid.Empty) return;

        var cities = AllCities.Where(x => x.GovernorateId == Governorate.GovernorateId);
        CitesList = new ObservableCollection<CityModel>(cities);

    }

    [RelayCommand]
    public void GetVIllagesByCityId()
    {
        if(City is null || City.CityId == Guid.Empty) return;

        IEnumerable<VillageModel>? villages = SearchVillageList.Where(x => x.CityId == City.CityId);
        VillagesList = new ObservableCollection<VillageModel>(villages);
    }

    [RelayCommand]
    public async Task GetAllVillage()
    {
        Result<List<VillageModel>>? villages = await unitOfWork.Service<VillageModel>().GetAllAsync($"{villagController}/GetAll");
        if(villages.Succeeded)
            SearchVillageList = new ObservableCollection<VillageModel>(villages.Data.OrderBy(x => x.ArabicName));

        else
            Validate(villages.Message, "خطاء", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public void FillSearchedVillage()
    {
        if(SearchVillage is null) return;
        VillageArabicName = SearchVillage.ArabicName;
        VillageEnglishName = SearchVillage.EnglishName;
        PostalCode = SearchVillage.PostalCode;
        VillagePopulation = SearchVillage.Population;
        VillageArea = SearchVillage.Area;
        VillageLocation = SearchVillage.Location ?? "";
        City = AllCities.FirstOrDefault(x => x.CityId == SearchVillage.CityId) ?? new();
        Governorate = GovernoratesList
            .FirstOrDefault(x => x.GovernorateId == City.GovernorateId) ?? new();
        Village = SearchVillage;
    }

    [RelayCommand]
    public async Task GetAllCities()
    {
        Result<List<CityModel>>? cities = await unitOfWork.Service<CityModel>().GetAllAsync($"{cityController}/GetAll");
        if(cities.Succeeded)
            AllCities = new ObservableCollection<CityModel>(cities.Data);

    }
}
