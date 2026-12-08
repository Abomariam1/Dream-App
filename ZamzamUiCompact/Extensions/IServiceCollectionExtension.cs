using System.Net.Http.Headers;
using Wpf.Ui.DependencyInjection;
using ZamzamUiCompact.ViewModels.Pages.CustomerProplems;
using ZamzamUiCompact.ViewModels.Pages.MaintenanceViewModels;
using ZamzamUiCompact.ViewModels.Pages.Reports;
using ZamzamUiCompact.Views.Pages.CustomerProplems;
using ZamzamUiCompact.Views.Pages.MaintenacePages;
using ZamzamUiCompact.Views.Pages.Reports;

namespace ZamzamUiCompact.Extensions;

public static class IServiceCollectionExtension
{
    public static void AddAllServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddServices();
        services.AddConfiguration(configuration);
        services.AddViewModel();
        services.AddViews();
        services.AddHttpFactory(configuration);
    }

    private static void AddServices(this IServiceCollection services)
    {
        services.AddNavigationViewPageProvider();
        services.AddHostedService<ApplicationHostService>();
        services.AddSingleton<IEncryption, Encryption>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<ISnackbarService, SnackbarService>();
        services.AddSingleton<IContentDialogService, ContentDialogService>();
        services.AddSingleton<INavigationWindow, MainWindow>();
        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddTransient(typeof(IGenericService<>), typeof(GenericService<>));
        services.AddTransient<ClientUser>();



    }

    private static void AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ClientUser>(configuration.GetSection("User"));
        services.Configure<LoginSettingsOptions>(configuration.GetSection("UserSettings"));
        services.Configure<AppConfig>(configuration.GetSection("AppConfig"));
        services.ConfigureOptions<AuthenticatedUserSetup>();

        services.AddSingleton((IConfigurationRoot)configuration);

    }

    private static void AddHttpFactory(this IServiceCollection services, IConfiguration configuration)
    {
        string baseAddress = configuration.GetSection("AppConfig:ServerUrl").Value ?? "http://dreamapp.runasp.net/api/v1"; //ServerUrl WebUrl

        SecureString? retrievedToken = CredentialCache.DefaultNetworkCredentials.SecurePassword;

        services.AddHttpClient("services", options =>
        {
            options.BaseAddress = new Uri($"{baseAddress}");
            options.DefaultRequestHeaders.Add("Accept", "application/json");
            ClientUser? usr = services.BuildServiceProvider().GetService<IOptionsMonitor<ClientUser>>()?.CurrentValue;
            //options.DefaultRequestHeaders.Add("Authorization", $"Bearer {usr.Token}");
            options.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", usr?.Token);

        });

        //services.AddHttpClient();
    }

    private static void AddViewModel(this IServiceCollection services)
    {
        services.AddSingleton<AppConfig>();
        services.AddSingleton<StartUpWindowViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<LoginWindowViewModel>();
        services.AddSingleton<DashboardViewModel>();
        services.AddSingleton<SettingsViewModel>();
        services.AddSingleton<DepartmentViewModel>();
        services.AddSingleton<EmployeeViewModel>();
        services.AddSingleton<CustomerViewModel>();
        services.AddSingleton<VillageViewModel>();
        services.AddSingleton<CityViewModel>();
        services.AddSingleton<CitiesViewModel>();
        services.AddSingleton<ItemsViewModel>();
        services.AddSingleton<SupplierViewModel>();
        services.AddSingleton<PurchaseViewModel>();
        services.AddSingleton<ReturnPurchasesViewModel>();
        services.AddSingleton<ReturnSalesViewModel>();
        services.AddSingleton<SalesViewModel>();
        services.AddSingleton<ReturnSalesViewModel>();
        services.AddSingleton<StokViewModel>();
        services.AddSingleton<SalesRepresentativeQueryViewModel>();
        services.AddSingleton<RegesterationViewModel>();
        services.AddSingleton<CustomerByNameQueryViewModel>();
        services.AddSingleton<InstallmentViewModel>();
        services.AddSingleton<CollectorVillageViewModel>();
        services.AddSingleton<InstallmentQueryViewModel>();
        services.AddSingleton<InstallmentCustomerDelayQueryViewModel>();
        services.AddSingleton<CollectorDailyCombienationQueryViewModel>();
        services.AddSingleton<SalesAgregationsViewModel>();
        services.AddSingleton<ReturnSalesQueryViewModel>();
        services.AddSingleton<ReturnSalesAgrigationsQueryViewModel>();
        services.AddSingleton<CitiesCollectorPivotViewModel>();
        services.AddTransient<PrintVillagesViewModel>();
        services.AddSingleton<CollectorItemsPivotViewModel>();
        services.AddSingleton<CollectorCustomersViewModel>();
        services.AddSingleton<AreasList>();
        services.AddSingleton<CandleViewModel>();
        services.AddSingleton<SaleCandlesViewModel>();
        services.AddSingleton<PrintToMaintenanceViewModel>();
        services.AddSingleton<CustomerProplemViewModel>();
        services.AddSingleton<SalesInstallmentsViewModel>();
        services.AddSingleton<AllCustomerDelayedViewModel>();
        services.AddTransient<InstallmentReportViewModel>();
        services.AddTransient<CollectorsAddedAndFinshedCustomersViewModel>();
        services.AddSingleton<ReportNotification>();
    }

    private static void AddViews(this IServiceCollection services)
    {
        services.AddSingleton<StartUpWindows>();
        services.AddSingleton<LoginWindow>();
        services.AddSingleton<MainWindow>();
        services.AddSingleton<DashboardPage>();
        services.AddSingleton<SettingsPage>();
        services.AddSingleton<DepartmentPage>();
        services.AddSingleton<EmployeePage>();
        services.AddSingleton<CustomerPage>();
        services.AddSingleton<CitiesPage>();
        services.AddSingleton<ItemsPage>();
        services.AddSingleton<SupplierPage>();
        services.AddSingleton<PurchasePage>();
        services.AddSingleton<ReturnPurchasePage>();
        services.AddSingleton<SalePage>();
        services.AddSingleton<ReturnSalesPage>();
        services.AddSingleton<StokePage>();
        services.AddSingleton<RegesterationPage>();
        services.AddSingleton<SalesRepresentativeQueryPage>();
        services.AddSingleton<CustomerByNameQueryPage>();
        services.AddSingleton<InstallmentPage>();
        services.AddSingleton<CollectorVillagesPage>();
        services.AddSingleton<InstallmentsQyueryPage>();
        services.AddSingleton<InstallmentCustomerDelayedQueryPage>();
        services.AddSingleton<CombienDailyPage>();
        services.AddSingleton<SalesAgrigations>();
        services.AddSingleton<ReturnSalesQueryPage>();
        services.AddSingleton<ReturnSalesAgrigationsQueryPage>();
        services.AddSingleton<CitiesCollectorpivot>();
        services.AddSingleton<PrintVillagesPage>();
        services.AddSingleton<CollectorItemsPivotPage>();
        services.AddSingleton<CollectorCustomersPage>();
        services.AddSingleton<CandlePage>();
        services.AddSingleton<SaleCandlesPage>();
        services.AddSingleton<PrintToMaintenancePage>();
        services.AddSingleton<CustomerProplemPage>();
        services.AddSingleton<SalesInstallments>();
        services.AddSingleton<AllCustomersDelayedPage>();
        services.AddSingleton<CollectorsAddedAndFinshedCustomersPage>();
        services.AddSingleton<ReportsPage>();
    }
}
