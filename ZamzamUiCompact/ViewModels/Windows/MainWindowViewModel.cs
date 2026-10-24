using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using ZamzamUiCompact.Views.Pages.CustomerProplems;
using ZamzamUiCompact.Views.Pages.MaintenacePages;
using MenuItem = Wpf.Ui.Controls.MenuItem;

namespace ZamzamUiCompact.ViewModels.Windows;

public partial class MainWindowViewModel : ObservableObject, IWindowEvent
{
    [ObservableProperty]
    private string _applicationTitle = "زمزم لفلاتر المياه";

    [ObservableProperty]
    private ObservableCollection<object> _menuItems =
    [
        new NavigationViewItem()
        {
            Content = "الرئيسية",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
            TargetPageType = typeof(DashboardPage),
            Name = "Home",
        },
        new NavigationViewItemSeparator(),
        new NavigationViewItem()
        {
            Content = "المناطق",
            Icon = new SymbolIcon { Symbol = SymbolRegular.DataArea24 },
            TargetPageType = typeof(CitiesPage)
        },
        new NavigationViewItem()
        {
            Content = "الاقسام",
            Icon = new SymbolIcon {Symbol = SymbolRegular.AlignTop24 },
            TargetPageType = typeof(DepartmentPage),
        },
        new NavigationViewItem()
        {
            Content = "الموظفين",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Person24 },
            TargetPageType = typeof(EmployeePage)
        },
        new NavigationViewItem()
        {
            Content = "الاصناف",
            Icon = new SymbolIcon { Symbol = SymbolRegular.TrayItemAdd24 },
            MenuItemsSource = new object[]
            {
                new NavigationViewItem()
                {
                    Content = "الاجهزة",
                    Icon = new SymbolIcon { Symbol = SymbolRegular.TrayItemAdd24 },
                    TargetPageType = typeof(ItemsPage)
                },
                new NavigationViewItem()
                {
                    Content = "الشمع",
                    Icon = new SymbolIcon { Symbol = SymbolRegular.TrayItemAdd24 },
                    TargetPageType = typeof(CandlePage)
                },


            },
        },
        new NavigationViewItem()
        {
            Content = "الموردين",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Sanitize24 },
            TargetPageType = typeof(SupplierPage)
        },
        new NavigationViewItem()
        {
            Content = "العملاء",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Person24 },
            MenuItemsSource = new object[]
            {
                new NavigationViewItem()
                {
                    Content= "ادارة العملاء",
                    Icon = new SymbolIcon{Symbol = SymbolRegular.Person24},
                    TargetPageType = typeof(CustomerPage)
                },
                new NavigationViewItem()
                {
                    Content= " بحث عن عميل",
                    Icon = new SymbolIcon{Symbol = SymbolRegular.Person24},
                    TargetPageType = typeof(CustomerByNameQueryPage)
                },
                new NavigationViewItem()
                {
                    Content= "ادارة مشاكل العملاء",
                    Icon = new SymbolIcon{Symbol = SymbolRegular.CodeBlock24},
                    TargetPageType = typeof(CustomerProplemPage)
                },

            }
        },
        new NavigationViewItem()
        {
            Content = "المشتريات",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Production24 },
            TargetPageType = typeof(PurchasePage)
        },
        new NavigationViewItem()
        {
            Content = "مرتجعات المشتريات",
            Icon = new SymbolIcon { Symbol = SymbolRegular.ArrowRedo24 },
            TargetPageType = typeof(ReturnPurchasePage),

        },
        new NavigationViewItem()
        {
            Content = "المبيعات",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Production24 },
            MenuItemsSource = new object[]
            {
                new NavigationViewItem()
                {
                    Content = "ادارة المبيعات",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.Sanitize24},
                    TargetPageType = typeof(SalePage)
                },
                new NavigationViewItem()
                {
                    Content = "تقارير مبيعات عن فترة",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.AppFolder24},
                    TargetPageType = typeof(SalesRepresentativeQueryPage)
                },
                new NavigationViewItem()
                {
                    Content = "تجميعات مبيعات",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.AppGeneric24},
                    TargetPageType = typeof(SalesAgrigations)
                },
                new NavigationViewItem()
                {
                    Content = "مبيعات اجلة عن فترة",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.AlignStraighten24},
                    TargetPageType = typeof(SalesInstallments)
                }
            }
        },
        new NavigationViewItem()
        {
            Content = "مرتجعات المبيعات",
            Icon = new SymbolIcon { Symbol = SymbolRegular.CaretDown24 },
            MenuItemsSource = new object[]
            {
                new NavigationViewItem()
                {
                    Content = "ادارة مرتجع مبيعات",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.CurrencyDollarEuro24},
                    TargetPageType = typeof(ReturnSalesPage),
                },
                new NavigationViewItem()
                {
                    Content = "تقارير مرتجعات المبيعات",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.CurrencyDollarEuro24},
                    TargetPageType = typeof(ReturnSalesQueryPage),
                },
                            new NavigationViewItem()
                {
                    Content = "تجميعات مرتجعات المبيعات",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.CurrencyDollarEuro24},
                    TargetPageType = typeof(ReturnSalesAgrigationsQueryPage),
                },
            }
        },
        new NavigationViewItem()
        {
            Content = "التحصيل",
            Icon = new SymbolIcon {Symbol =SymbolRegular.CurrencyDollarEuro24},
            MenuItemsSource = new object[]
            {
                new NavigationViewItem()
                {
                    Content = "ادارة التحصيل",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.CurrencyDollarEuro24},
                    TargetPageType = typeof(InstallmentPage)
                },
                new NavigationViewItem()
                {
                    Content = "ادارة مناطق المحصلين",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.DataArea24},
                    TargetPageType = typeof(CollectorVillagesPage)
                },
                new NavigationViewItem()
                {
                    Content = "تقارير محصل عن فترة",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.CalendarDate24},
                    TargetPageType = typeof(InstallmentsQyueryPage)
                },
                new NavigationViewItem()
                {
                    Content = "سواقط محصل",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.ArrowAutofitDown24},
                    TargetPageType = typeof(InstallmentCustomerDelayedQueryPage)
                },
                new NavigationViewItem()
                {
                    Content = "كل السواقط",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.ArrowAutofitDown24},
                    TargetPageType = typeof(AllCustomersDelayedPage)
                },

                new NavigationViewItem()
                {
                    Content = "اجماليات",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.DataBarVertical32},
                    TargetPageType = typeof(CombienDailyPage)
                },
                new NavigationViewItem()
                {
                    Content = "توزيعة البلاد للمحصلين ",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.DataBarVertical32},
                    TargetPageType = typeof(CitiesCollectorpivot)
                },
                new NavigationViewItem()
                {
                    Content = "طباعة مناطق للتحصيل",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.DataBarVertical32},
                    TargetPageType = typeof(PrintVillagesPage)
                },
                new NavigationViewItem()
                {
                    Content = "بيانات الاصناف للمحصلين",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.DataBarVertical32},
                    TargetPageType = typeof(CollectorItemsPivotPage)
                },
                new NavigationViewItem()
                {
                    Content = "بيانات العملاء للمحصلين",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.DataBarVertical32},
                    TargetPageType = typeof(CollectorCustomersPage)
                },
                new NavigationViewItem()
                {
                    Content = "احصائيات العملاء المضافين والمنتهين",
                    Icon = new SymbolIcon {Symbol = SymbolRegular.DataBarVertical32},
                    TargetPageType = typeof(CollectorsAddedAndFinshedCustomersPage)
                }

            }
        },
        new NavigationViewItem()
        {
            Content = "الصيانة",
            Icon = new SymbolIcon { Symbol = SymbolRegular.DrinkMargarita24 },
            MenuItemsSource = new object[]
            {
                new NavigationViewItem
                {
                    Content="بيع شمع",
                    Icon = new SymbolIcon{Symbol = SymbolRegular.Filter24},
                    TargetPageType = typeof(SaleCandlesPage),
                    TargetPageTag = "شاشة بيع الشمع"
                },
                new NavigationViewItem
                {
                    Content="طباعة عملاء للصيانة",
                    Icon = new SymbolIcon{Symbol = SymbolRegular.Print24},
                    TargetPageType = typeof(PrintToMaintenancePage),
                }

            }
        },
        new NavigationViewItem()
        {
            Content = "المستخدمين",
            Icon = new SymbolIcon { Symbol = SymbolRegular.ArrowCircleUp24 },
            TargetPageType = typeof(RegesterationPage)
        },
    ];

    [ObservableProperty]
    private ObservableCollection<object> _footerMenuItems =
    [
        new NavigationViewItem()
        {
            Content = "Settings",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
            TargetPageType = typeof(SettingsPage)
        }
    ];

    [ObservableProperty]
    private ObservableCollection<MenuItem> _trayMenuItems =
    [
        new MenuItem { Header = "Home", Tag = "tray_home" },
    ];

    [ObservableProperty]
    public ClientUser _user;

    [ObservableProperty]
    public string _role = string.Empty;
    private readonly IServiceProvider _provider;

    public MainWindowViewModel(IServiceProvider provider,
        IOptionsMonitor<ClientUser> options)
    {
        _provider = provider;
        User = options.CurrentValue;
        GetRoles();
    }

    public Action Close { get; set; } = () => { };

    [RelayCommand]
    public void Logout()
    {
        JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true, WriteIndented = true };
        UserSettingsOPtions settingsOPtions = new();
        string newUserSettings = JsonSerializer.Serialize(settingsOPtions, options);
        string loginSettingsPath = "C:\\Zamzam\\UserSettings.json";
        File.WriteAllText(loginSettingsPath, newUserSettings);

        string? appPath = Environment.ProcessPath;
        Process.Start(appPath);
        Environment.Exit(0);
        //CloseWindow();
        //ShowLoginWindow();
    }

    [RelayCommand]
    public void CloseMain() => Application.Current.Shutdown();

    private void ShowLoginWindow()
    {
        GetRoles();
        //var clameBytes = Convert.FromBase64String();
        LoginWindow? window = _provider.GetRequiredService<LoginWindow>();
        window.Show();
    }

    private void GetRoles()
    {
        if(string.IsNullOrEmpty(User.Token))
            return;
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadToken(User.Token) as JwtSecurityToken;

        var claims = jsonToken?.Claims;
        string? userName = claims?.FirstOrDefault(claim => claim.Type == "unique_name")?.Value;
        var userId = claims?.FirstOrDefault(claim => claim.Type == "nameid")?.Value;
        var exp = claims?.FirstOrDefault(claim => claim.Type == "exp")?.Value;
        var expDate = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp));
        Role = claims?.FirstOrDefault(claim => claim.Type == "role")?.Value ?? string.Empty;
        MenuItems.Where(MenuItems => MenuItems is NavigationViewItem item && item.TargetPageType != null)
            .ToList()
            .ForEach(item =>
            {
                if(item is NavigationViewItem navItem)
                {
                    if((string)navItem.Content == "المستخدمين" && Role != "admin")
                    {
                        MenuItems.Remove(item);
                    }
                }
            });
    }

    public bool CanClose() => true;
    public void CloseWindow() => Close?.Invoke();

}
