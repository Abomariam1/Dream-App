using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for ReturnSalesQueryPage.xaml
/// </summary>
public partial class ReturnSalesQueryPage: INavigableView<ReturnSalesQueryViewModel>
{
    public ReturnSalesQueryViewModel ViewModel { get; set; }
    public ReturnSalesQueryPage(ReturnSalesQueryViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void AsCollector_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is EmployeeLiteModel emp)
        {
            ViewModel.Representative = emp;
        }

    }
}
