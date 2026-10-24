using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for CollectorCustomersPage.xaml
/// </summary>
public partial class CollectorCustomersPage: INavigableView<CollectorCustomersViewModel>
{
    public CollectorCustomersViewModel ViewModel { get; }
    public CollectorCustomersPage(CollectorCustomersViewModel viewModel)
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
