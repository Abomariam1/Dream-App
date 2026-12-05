namespace ZamzamUiCompact.ViewModels.Pages;

public partial class CityViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : BaseValidator
{
    const string cityController = "City";

    #region City Properities
    [ObservableProperty] int _cityId;

    [Required]
    [MaxLength(20)]
    [MinLength(2)]
    [ObservableProperty] string _cityArabicName = string.Empty;

    [Required]
    [MaxLength(20)]
    [MinLength(2)]
    [ObservableProperty] string _cityEnglishName = string.Empty;

    [Required]
    [MaxLength(20)]
    [MinLength(2)]
    [ObservableProperty] string _cityCapital = string.Empty;

    [ObservableProperty] int _cityPopulation; // التعداد السكاني

    [ObservableProperty] decimal _cityArea; // مساحة المنطقة بالكيلو متر مربع

    [MaxLength(250)]
    [ObservableProperty] string _citylocation = string.Empty;
    #endregion

    [ObservableProperty] CityModel _city = new();
    [ObservableProperty] ObservableCollection<CityModel> _citiesList = [];

    [ObservableProperty] GovernorateModel _governorate = new();
    [ObservableProperty] ObservableCollection<GovernorateModel> _governoratesList = [];

    [RelayCommand]
    public async Task Startup()
    {
        await GetGovernorates();
    }

    private async Task GetGovernorates()
    {
        Result<List<GovernorateModel>>? governorates = await unitOfWork.Service<GovernorateModel>().GetAllAsync($"{cityController}/GetAlGovernorates");
        GovernoratesList = new ObservableCollection<GovernorateModel>(governorates.Data);
    }

    [RelayCommand]
    public async Task GetCities()
    {

        if(Governorate == null || Governorate.GovernorateId == Guid.Empty) return;

        var cities = await unitOfWork.Service<CityModel>().GetAllAsync($"{cityController}/GetAllByGovernoreteId/{Governorate.GovernorateId}");
        if(cities.Succeeded)
            CitiesList = new ObservableCollection<CityModel>(cities.Data);
        else
            Validate(cities.Message, "خطاء", InfoBarSeverity.Error);

    }
    [RelayCommand]
    public async Task AddCity()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        var exist = CitiesList.Where(x => x.ArabicName == CityArabicName).Any();
        if(exist)
        {
            Validate("هذه المنطقة مسجلة من قبل", "Error", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد اضافة مركز {CityArabicName} ؟",
            Title = "اضافة  مركز",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;


        CityModel city = new()
        {
            ArabicName = CityArabicName,
            EnglishName = CityEnglishName,
            Capital = CityCapital,
            Population = CityPopulation,
            Area = CityArea,
            Location = Citylocation,
            GovernorateId = Governorate.GovernorateId,
        };
        Result<CityModel>? response = await unitOfWork.Service<CityModel>().AddAsync(cityController, city);
        if(response.Succeeded)
        {
            City = response.Data;
            CitiesList.Add(City);
            Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
        } else
            Validate(response.Message, "Error", InfoBarSeverity.Error);


    }

    [RelayCommand]
    public async Task UpdateCity()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }

        if(City is null || City.CityId == Guid.Empty)
        {
            Message = "يجب اختيار منطقة للتعديل";
            return;
        }
        if(City == null || City.CityId == Guid.Empty) return;

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد تعديل مركز {CityArabicName} ؟",
            Title = "تعديل  مركز",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        CityModel? toUpdate = new()
        {
            CityId = City.CityId,
            ArabicName = CityArabicName,
            EnglishName = CityEnglishName,
            Capital = CityCapital,
            Population = CityPopulation,
            Area = CityArea,
            Location = Citylocation,
            GovernorateId = Governorate.GovernorateId,
        };
        Result<CityModel>? response = await unitOfWork.Service<CityModel>().UpdateAsync(cityController, toUpdate);
        if(response.Succeeded)
        {
            City = response.Data;
            int index = CitiesList.IndexOf(CitiesList.SingleOrDefault(x => x.CityId == City.CityId)!);
            if(index >= 0)
            {
                CitiesList[index] = City;
            }
            Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
        } else
        {
            Validate(response.Message, "Error", InfoBarSeverity.Error);
        }

    }

    [RelayCommand]
    public async Task DeleteCity()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        if(City is null || City.CityId == Guid.Empty) return;

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد حذف المركز {CityArabicName} ؟",
            Title = "حذف  مركز",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        Result<int>? response = await unitOfWork.Service<VillageModel>().DeleteAsync($"{cityController}/{City.CityId}");
        if(response.Succeeded)
        {
            CitiesList.Remove(City);
            Validate(response.Message, "Succeeded", InfoBarSeverity.Success);
        } else
            Validate(response.Message, "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public void FillText()
    {
        if(City is null) return;
        CityArabicName = City.ArabicName;
        CityEnglishName = City.EnglishName;
        CityCapital = City.Capital;
        CityPopulation = City.Population;
        CityArea = City.Area;
        Citylocation = City.Location ?? "";
    }

}

