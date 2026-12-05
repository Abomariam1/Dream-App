using Microsoft.Extensions.Logging;

namespace ZamzamUiCompact.ViewModels.Windows;

public partial class StartUpWindowViewModel(
    IUnitOfWork unitOfWork,
    IOptionsMonitor<LoginSettingsOptions> settings,
    IOptionsMonitor<ClientUser> user,
    IContentDialogService dialogService,
    IServiceProvider provider,
    ILogger<StartUpWindowViewModel> logger) : ObservableObject, IWindowEvent
{
    private const string account = "Account/getuser";
    private DispatcherTimer _timer = new()
    {
        Interval = TimeSpan.FromMilliseconds(20)
    };

    [ObservableProperty]
    private int _progress;
    public Action Close { get; set; } = () => { };

    [RelayCommand]
    public async Task UserValidation()
    {
        _timer.Tick += Timer_Tick;
        _timer.Start();
        LoginSettingsOptions? opt = settings.CurrentValue ?? new();
        if(opt.IsAutoLogging)
        {
            try
            {
                Result<ClientUser>? checkAuth = await unitOfWork.Service<ClientUser>().GetByIdAsync(account);
                if(checkAuth.Succeeded)
                {
                    INavigationWindow? main = provider.GetRequiredService<INavigationWindow>();
                    if(main != null)
                    {
                        main.ShowWindow();
                        main.Navigate(typeof(DashboardPage));
                        CloseWindow();
                        logger.LogInformation("the user {user} Is active", user.CurrentValue.UserName);
                        return;
                    } else
                    {
                        ContentDialogResult dialog = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
                        {
                            Content = "هناك خطاء ما، برجاء الاتصال بالمبرمج",
                            Title = "خطاء",
                            CloseButtonText = "اغلاق",
                        });
                        logger.LogError("An error with Activation program with the user {user} Is active", user.CurrentValue.UserName);

                        Application.Current.Shutdown();
                    }
                }
            } catch(Exception e)
            {
                logger.LogError("Error in start up => {err}", e.Message);
            }
        } else
        {
            LoginWindow? window = provider.GetRequiredService<LoginWindow>();
            if(window != null)
            {
                window.Show();
                CloseWindow();
            } else
            {
                ContentDialogResult dialog = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
                {
                    Content = "هناك خطاء ما، برجاء الاتصال بالمبرمج",
                    Title = "خطاء",
                    CloseButtonText = "اغلاق",
                });
                logger.LogError("An error with Activation LogIn window with the user {user} Is active", user.CurrentValue.UserName);

                Application.Current.Shutdown();
            }
        }

    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        // Update the progress at each tick
        Progress += 10; // Example: Increase the progress by 10 units

        // Stop the timer when the progress reaches the maximum value (optional)
        if(Progress >= 2)
        {
            StopAutoProgress();
        }

    }

    private void StopAutoProgress()
    {
        // Stop the timer when needed
        _timer?.Stop();

    }

    public bool CanClose() => true;

    [RelayCommand]
    public void CloseWindow() => Close?.Invoke();

}


