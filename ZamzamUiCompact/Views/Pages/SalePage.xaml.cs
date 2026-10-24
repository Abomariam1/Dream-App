using ZamzamUiCompact.Models.Customers;

namespace ZamzamUiCompact.Views.Pages;

/// <summary>
/// Interaction logic for SalePage.xaml
/// </summary>
public partial class SalePage : INavigableView<SalesViewModel>
{
    public SalesViewModel ViewModel { get; }
    public SalePage(SalesViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
        invoiceTypeCB.SelectedIndex = 1;
    }

    private void NumberBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if(sender is NumberBox numberBox)
        {
            int num = Convert.ToInt32(numberBox?.Text);
            InstallEndDP.SelectedDate = salDateDP.SelectedDate!.Value.AddMonths(num);
        }
    }

    private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is CustomerLiteModel customerLiteModel)
            ViewModel.SearchCustomer = customerLiteModel;
    }

    private void AutoSuggestBox_SuggestionChosen_1(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is CustomerModel customer)
            ViewModel.Customer = customer;
    }

    private void villageBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is VillageModel village)
            ViewModel.Village = village;

    }

    private void oldCustomerBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is CustomerLiteModel customerLiteModel)
            ViewModel.SearchCustomer = customerLiteModel;
    }

    private void installmentValue_LostFocus(object sender, RoutedEventArgs e)
    {
        if(InstallCountBox.Value.HasValue) // Ensure Balance is not null
        {
            int num = Convert.ToInt32(InstallCountBox.Value.Value); // Use Balance.Balance to access the double? value
            InstallEndDP.SelectedDate = salDateDP.SelectedDate!.Value.AddMonths(num);
        }

    }

    private void AutoSuggestBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        IOrderedEnumerable<CustomerLiteModel>? custList = ViewModel.SearchCustomerList.Where(c => c.CustomerName.Contains(args.Text)).OrderBy(c => c.CustomerName);
        ViewModel.SearchedCustomers = new ObservableCollection<CustomerLiteModel>(custList);

    }

}
