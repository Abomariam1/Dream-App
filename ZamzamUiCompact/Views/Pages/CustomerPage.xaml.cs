using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Views.Pages;
/// <summary>
/// Interaction logic for CustomerPage.xaml
/// </summary>
public partial class CustomerPage: INavigableView<CustomerViewModel>
{
    public CustomerViewModel ViewModel { get; }
    public CustomerPage(CustomerViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void AutoVillageBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is VillageLiteModel vilg)
        {
            ViewModel.SearchVillage = vilg;
            //ViewModel.FillSearchedCustomer();
        }
    }
}
