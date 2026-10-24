using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.MaintenanceViewModels;

namespace ZamzamUiCompact.Views.Pages.MaintenacePages;
/// <summary>
/// Interaction logic for SaleCandlesPage.xaml
/// </summary>
public partial class SaleCandlesPage: INavigableView<SaleCandlesViewModel>
{
    public SaleCandlesViewModel ViewModel { get; }
    public SaleCandlesPage(SaleCandlesViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void CustAuto_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is CustomerLiteModel customer)
            ViewModel.Customer = customer;
    }

    private void EmpAuto_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is EmployeeLiteModel employee)
            ViewModel.Employee = employee;
    }

    private void VilAuto_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is VillageLiteModel village)
            ViewModel.Village = village;
    }
}
