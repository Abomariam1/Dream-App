using ZamzamUiCompact.Models.Customers;

namespace ZamzamUiCompact.Views.Pages;

/// <summary>
/// Interaction logic for ReturnSalesPage.xaml
/// </summary>
public partial class ReturnSalesPage: INavigableView<ReturnSalesViewModel>
{
    public ReturnSalesViewModel ViewModel { get; }
    public ReturnSalesPage(ReturnSalesViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is CustomerLiteModel customerLiteModel)
            ViewModel.Customer = customerLiteModel;

    }
}
