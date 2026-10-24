using Microsoft.Extensions.Logging;

namespace ZamzamUiCompact.ViewModels.Windows;

public partial class LoginWindowViewModel(
    IServiceProvider provider,
    IUnitOfWork unitOfWork,
    ClientUser auth,
    ILogger<LoginWindowViewModel> logger) : ObservableValidator, IWindowEvent
{
    //IOptionsMonitor<ClientUser> monitor,

    const string accountController = "Account";

    [ObservableProperty]
    private string _applicationTitle = "زمزم لفلاتر المياه";

    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private string _passwordStr = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private Dictionary<string, List<string>> _errors = [];

    [ObservableProperty]
    private bool _rememberPassword = false;

    [ObservableProperty]
    private bool _autoLoggin = false;

    [ObservableProperty]
    private bool _isFileExists;
    public Action Close { get; set; } = () => { };


    [RelayCommand]
    public async Task Login()
    {

        try
        {
            if(!string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(PasswordStr))
            {
                var usr = new
                {
                    UserName,
                    Password = PasswordStr
                };
                Result<ClientUser>? result = await unitOfWork.Service<ClientUser>()
                    .SendPostRequst("Account/login", usr);

                if(result.Succeeded)
                {
                    auth = result.Data;
                    auth.UserName = UserName;
                    auth.Password = PasswordStr;
                    LoginSettingsOptions? setting = new()
                    {
                        IsAutoLogging = AutoLoggin,
                        IsPasswordRemmemberd = RememberPassword,
                        LogedInAt = DateTime.Now,
                    };

                    JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true, WriteIndented = true };
                    UserSettingsOPtions settingsOPtions = new()
                    {
                        ClientUser = auth,
                        UserSettings = setting
                    };
                    string newUserSettings = JsonSerializer.Serialize(settingsOPtions, options);

                    string loginSettingsPath = "C:\\Zamzam\\UserSettings.json";


                    File.WriteAllText(loginSettingsPath, newUserSettings);

                    //var conf = configuration as IConfigurationRoot;
                    //conf.Bind("User", auth);
                    //conf.Bind("UserSettings", setting);
                    //conf.Reload();
                    //Restarting the program

                    //string appPath = Process.GetCurrentProcess().MainModule.FileName;
                    logger.LogInformation("User {user} LogedIn At {date}", UserName, setting.LogedInAt);

                    //ShowMainWindow(provider);
                    //CloseWindow();
                    Application.Current.Shutdown();
                    //string? appPath = Environment.ProcessPath;
                    //Environment.Exit(0);
                    //Process.Start(appPath);
                } else
                {
                    ErrorMessage = result.Message;

                    return;
                }
            } else
            {
                ErrorMessage = "يجب ادخال اسم المستخدم وكلمة المرور";
            }
        } catch(Exception e)
        {
            ErrorMessage = e.Message;
            logger.LogError("An error occured in LoginWindow with user {user}", auth.UserName);
            return;
        }
    }

    [RelayCommand]
    public void CloseNow() => Application.Current.Shutdown();
    public bool CanClose() => true;
    public void CloseWindow() => Close?.Invoke();


    private static void ShowMainWindow(IServiceProvider provider)
    {
        INavigationWindow? window = provider.GetRequiredService<MainWindow>();
        window.ShowWindow();
        window.Navigate(typeof(DashboardPage));
    }


}
