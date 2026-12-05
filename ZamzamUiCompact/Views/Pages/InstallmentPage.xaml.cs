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
            ProductInstalmentModel? selectedCustomer = (ProductInstalmentModel)custList.SelectedItem;
            if(selectedCustomer != null)
            {
                ViewModel.CustomerProductInstallment = selectedCustomer;
                var customerId = selectedCustomer.CustomerInstallmentId;
                var customer = ViewModel.Customers.FirstOrDefault(c => c.Id == customerId);
                ViewModel.Customer = customer;
                foreach(InstallmentModel inst in selectedCustomer.Installments)
                {
                    ViewModel.CustomerInstallments.Add(inst);
                }
            }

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

    private void CustList_Selected(object sender, RoutedEventArgs e)
    {
        if(sender is Wpf.Ui.Controls.ListView custList)
        {
            CustomerInstallmentBalanceModel? selectedProduct = (CustomerInstallmentBalanceModel)custList.SelectedItem;
            if(selectedProduct != null)
            {
                ViewModel.Customer = selectedProduct;
            }

        }

    }

    private void InstalList_Selected(object sender, RoutedEventArgs e)
    {
        if(sender is Wpf.Ui.Controls.DataGrid custList)
        {
            InstallmentModel? selectedProduct = (InstallmentModel)custList.SelectedItem;
            if(selectedProduct != null)
            {
                ViewModel.CustomerInstallment = selectedProduct;
            }

        }
    }
}
