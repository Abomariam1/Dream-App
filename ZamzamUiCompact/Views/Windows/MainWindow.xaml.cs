// Copyright (C) Leszek Pomianowski and WPF UI Contributors.
// All Rights Reserved.

namespace ZamzamUiCompact.Views.Windows;

public partial class MainWindow: INavigationWindow
{
    public MainWindowViewModel ViewModel { get; }
    public MainWindow(
        MainWindowViewModel viewModel,
        INavigationViewPageProvider navigationViewPageProvider,
        INavigationService navigationService,
        IServiceProvider serviceProvider,
        ISnackbarService snackbarService,
        IContentDialogService contentDialogService
    )
    {
        SystemThemeWatcher.Watch(this);
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
        SetPageService(navigationViewPageProvider);
        // This Source Code Form is subject to the terms of the MIT License.
        contentDialogService.SetDialogHost(RootContentDialog);
        // If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
        navigationService.SetNavigationControl(NavigationView);
        snackbarService.SetSnackbarPresenter(SnackbarPresenter);
        //contentDialogService.SetContentPresenter(RootContentDialog);
        Application.Current.MainWindow = this;
        NavigationView.SetServiceProvider(serviceProvider);
    }


    public void SetServiceProvider(IServiceProvider serviceProvider) => NavigationView.SetServiceProvider(serviceProvider);
    //public void SetPageService(IPageService pageService) => NavigationView.SetPageService(pageService);
    public void ShowWindow() => Show();
    public INavigationView GetNavigation() => NavigationView;
    public bool Navigate(Type pageType) => NavigationView.Navigate(pageType);
    public void CloseWindow() => Close();

    private void TitleBar_Loaded(object sender, RoutedEventArgs e)
    {
        var colr = (Brush)App.Current.Resources["TextFillColorPrimaryBrush"];
        TitleBar.ButtonsForeground = colr;
    }

    public void SetPageService(INavigationViewPageProvider navigationViewPageProvider) =>
        NavigationView.SetPageProviderService(navigationViewPageProvider);
}
