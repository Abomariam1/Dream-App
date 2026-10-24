namespace ZamzamUiCompact.ViewModels.Pages;

public partial class CitiesViewModel(VillageViewModel villageViewModel, CityViewModel cityViewModel): BaseValidator
{
    [ObservableProperty] VillageViewModel _villageViewModel = villageViewModel;
    [ObservableProperty] CityViewModel _cityViewModel = cityViewModel;
}

