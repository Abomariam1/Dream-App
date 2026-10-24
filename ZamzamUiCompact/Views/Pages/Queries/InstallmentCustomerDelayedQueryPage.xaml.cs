using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for InstallmentCustomerDelayedQueryPage.xaml
/// </summary>
public partial class InstallmentCustomerDelayedQueryPage: INavigableView<InstallmentCustomerDelayQueryViewModel>
{
    public InstallmentCustomerDelayQueryViewModel ViewModel { get; set; }
    public InstallmentCustomerDelayedQueryPage(InstallmentCustomerDelayQueryViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is EmployeeLiteModel emp)
        {
            ViewModel.Employee = emp;
        }

    }
}
