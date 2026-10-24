using MessageBox = System.Windows.MessageBox;

namespace ZamzamUiCompact;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    static bool createdNew;
    private const string appGUID = "ZamzamGui";

    private const string appName = "ZamzamApplication";
    private static readonly IHost _host = Host
        .CreateDefaultBuilder()
        .ConfigureAppConfiguration(builder =>
        {
            JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true, WriteIndented = true };
            builder.SetBasePath(Directory.GetCurrentDirectory());

            var isExist = File.Exists("appsettings.json");
            if(!isExist)
            {
                var settings = JsonSerializer.Serialize<AppConfig>(new(), options);
                string path = Path.Combine(Assembly.GetExecutingAssembly().Location, "appsettings.json");
                File.WriteAllText(path, settings);
            }
            builder.AddJsonFile("appsettings.json", false, true);

            string loggerDir = "C:\\Zamzam";
            var isLoggerDireExisit = Directory.Exists(loggerDir);
            if(!isLoggerDireExisit) Directory.CreateDirectory(loggerDir);

            string userSettingsJson = JsonSerializer.Serialize(new UserSettingsOPtions(), options);
            string userSettingsPath = "C:\\Zamzam\\UserSettings.json";

            if(!File.Exists(userSettingsPath))
            {
                File.WriteAllText(userSettingsPath, userSettingsJson);
            }
            builder.AddJsonFile(userSettingsPath, false, true);

        })
        .ConfigureLogging((context, loger) =>
        {
            loger.AddSerilog(Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(context.Configuration)
                .CreateLogger());
            loger.Services.AddSingleton(loger);
        })
        .UseSerilog()
        .ConfigureServices((context, services) =>
        {
            services.AddAllServices(context.Configuration);

        })
        .Build();

    /// <summary>
    /// Gets registered service.
    /// </summary>
    /// <typeparam name="T">Type of the service to get.</typeparam>
    /// <returns>Instance of the service or <see langword="null"/>.</returns>
    public static T? GetService<T>()
        where T : class => _host.Services.GetService(typeof(T)) as T;

    /// <summary>
    /// Occurs when the application is loading.
    /// </summary>
    /// 
    [STAThread]
    private void OnStartup(object sender, StartupEventArgs e)
    {
        Mutex mutex = new(false, $"Global\\{appGUID}");
        //mutex.WaitOne();
        createdNew = mutex.WaitOne(0, false);
        if(!createdNew)
        {
            var msg = MessageBox.Show("البرنامج مستخدم بالفعل");

            App.Current.Shutdown();
        }
        CultureInfo info = new("ar-EG");
        Thread.CurrentThread.CurrentCulture = info;
        Thread.CurrentThread.CurrentUICulture = info;

        var flowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.Name)));

        FrameworkElement.FlowDirectionProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(flowDirection));
        ApplicationThemeManager.Apply(ApplicationTheme.Dark, WindowBackdropType.Acrylic);

        _host.Start();
    }

    /// <summary>
    /// Occurs when the application is closing.
    /// </summary>
    private async void OnExit(object sender, ExitEventArgs e)
    {
        await _host.StopAsync();
        GC.Collect();
        _host.Dispose();
    }

    /// <summary>
    /// Occurs when an exception is thrown by an application but not handled.
    /// </summary>
    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        Log.Logger.Fatal("An Critical error is happend with {sender} and Error is {err} ", sender.ToString(), e.Exception.Message);
    }

    public static string FindProjectPath(string filePath)
    {
        string directory = Path.GetDirectoryName(filePath)!;
        while(directory != null)
        {
            // Check if the directory contains a specific file indicating it's the root of the project
            if(File.Exists(Path.Combine(directory, "ZamzamUiCompact.csproj"))) // Change "project.config" to the name of the file indicating the root of the project
            {
                return directory;
            }

            // Move to the parent directory
            directory = Directory.GetParent(directory)?.FullName!;
        }

        return ""; // Project path not found
    }

}
