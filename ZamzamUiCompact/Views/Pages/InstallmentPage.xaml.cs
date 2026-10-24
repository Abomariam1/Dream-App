using System.Windows.Controls;
using ZamzamUiCompact.Models.Customers;
using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Views.Pages;

public partial class InstallmentPage : INavigableView<InstallmentViewModel>
{
    public InstallmentViewModel ViewModel { get; set; }
    public InstallmentPage(InstallmentViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void villageCBO_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is VillageLiteModel village)
            ViewModel.Village = village;
    }

    private void CustList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if(sender is Wpf.Ui.Controls.ListView custList)
        {
            CustomerInstallmentBalanceModel? selectedCustomer = (CustomerInstallmentBalanceModel)custList.SelectedItem;
            if(selectedCustomer != null)
                ViewModel.Customer = selectedCustomer;

        }
    }

    private void NameAuto_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is CustomerLiteModel cust)
            ViewModel.CustomerLite = cust;

    }

    private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    {
        var dt = sender as DatePicker;
        ViewModel.InstallmentDate = dt.SelectedDate ?? DateTime.Now;
    }

    private void NameAuto_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        IOrderedEnumerable<CustomerLiteModel>? custList = ViewModel.CustomerLites.Where(c => c.CustomerName.Contains(args.Text)).OrderBy(c => c.CustomerName);
        ViewModel.SearchedCustomers = new ObservableCollection<CustomerLiteModel>(custList);
    }
}
