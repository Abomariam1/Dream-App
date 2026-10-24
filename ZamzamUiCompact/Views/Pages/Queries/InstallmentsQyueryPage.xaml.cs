using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for InstallmentsQyueryPage.xaml
/// </summary>
public partial class InstallmentsQyueryPage: INavigableView<InstallmentQueryViewModel>
{
    public InstallmentQueryViewModel ViewModel { get; set; }
    public InstallmentsQyueryPage(InstallmentQueryViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void RbTowDates_Checked(object sender, RoutedEventArgs e)
    {
        AsCollector.IsEnabled = false;
        DpFrom.IsEnabled = true;
        DpTo.IsEnabled = true;
        ViewModel.IsTwoDatesChecked = true;
        ViewModel.IsCollectorTwoDatesChecked = false;
        ViewModel.IsTodayChecked = false;
    }

    private void RbCollectorTowDates_Checked(object sender, RoutedEventArgs e)
    {
        AsCollector.IsEnabled = true;
        DpFrom.IsEnabled = true;
        DpTo.IsEnabled = true;
        ViewModel.IsTwoDatesChecked = false;
        ViewModel.IsCollectorTwoDatesChecked = true;
        ViewModel.IsTodayChecked = false;
    }

    private void RbCollectorToday_Checked(object sender, RoutedEventArgs e)
    {
        if(AsCollector is null || DpFrom is null || DpTo is null) return;
        AsCollector.IsEnabled = true;
        DpFrom.IsEnabled = false;
        DpTo.IsEnabled = false;
        ViewModel.IsTwoDatesChecked = false;
        ViewModel.IsCollectorTwoDatesChecked = false;
        ViewModel.IsTodayChecked = true;

    }

    private void AsCollector_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is EmployeeLiteModel vilg)
        {
            ViewModel.Employee = vilg;
        }

    }
}
