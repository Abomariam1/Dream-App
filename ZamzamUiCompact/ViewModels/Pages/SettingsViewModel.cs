
using INavigationAware = Wpf.Ui.Abstractions.Controls.INavigationAware;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class SettingsViewModel: ObservableObject, INavigationAware
{
    private bool _isInitialized = false;

    [ObservableProperty]
    private string _appVersion = string.Empty;

    [ObservableProperty]
    private SystemTheme _currentTheme = SystemTheme.Dark;

    public void OnNavigatedTo()
    {
        if(!_isInitialized)
            InitializeViewModel();
    }

    public void OnNavigatedFrom() { }

    private void InitializeViewModel()
    {
        //CurrentTheme = (SystemTheme)ApplicationThemeManager.GetAppTheme();
        CurrentTheme = SystemTheme.Dark;
        AppVersion = $"زمزم لفلاتر المياه - الاصدار  {GetAssemblyVersion()}";

        _isInitialized = true;
    }

    private string GetAssemblyVersion()
    {
        return Assembly.GetExecutingAssembly().GetName().Version?.ToString()
            ?? string.Empty;
    }

    [RelayCommand]
    private void OnChangeTheme(string parameter)
    {
        switch(parameter)
        {
            case "theme_light":
                if(CurrentTheme == SystemTheme.Light)
                    break;

                ApplicationThemeManager.Apply(ApplicationTheme.Light, WindowBackdropType.Acrylic);
                CurrentTheme = SystemTheme.Light;

                break;

            default:
                if(CurrentTheme == SystemTheme.Dark)
                    break;

                ApplicationThemeManager.Apply(ApplicationTheme.Dark, WindowBackdropType.Acrylic);
                CurrentTheme = SystemTheme.Dark;

                break;
        }
    }

    public Task OnNavigatedToAsync() => Task.CompletedTask;
    public Task OnNavigatedFromAsync() => Task.CompletedTask;
}
