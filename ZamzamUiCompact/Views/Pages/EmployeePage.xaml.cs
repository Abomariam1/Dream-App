using System.Windows.Input;

namespace ZamzamUiCompact.Views.Pages;

/// <summary>
/// Interaction logic for EmployeePage.xaml
/// </summary>
public partial class EmployeePage: INavigableView<EmployeeViewModel>
{
    public EmployeePage(EmployeeViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
    }

    public EmployeeViewModel ViewModel { get; }

    private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {

        if(e.NewValue is EmployeeModel emp)
        {
            ViewModel.SelectedEmployee = emp;
            ViewModel.FillProperities();
        }
    }

    private void autoBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        var ky = sender as AutoSuggestBox;
        if(ky != null)
        {
            var txt = args.Text;
        }
    }

    private void autoBox_KeyUp(object sender, KeyEventArgs e)
    {
        if(e.Key == Key.Escape) { return; }
        if(e.Key == Key.Enter)
        {
            if(sender is AutoSuggestBox suggestBox)
            {
                EmployeeModel? emp = ViewModel.Employees.Where(x => x.EmployeeName == suggestBox.Text).FirstOrDefault();
                ViewModel.SelectedEmployee = emp == null ? ViewModel.SelectedEmployee : emp;
                ViewModel.FillProperities();
            }

        }
    }

    private void NumberBox_KeyDown(object sender, KeyEventArgs e)
    {
        if((e.Key < Key.D0 || e.Key > Key.D9) && (e.Key < Key.NumPad0 || e.Key > Key.NumPad9))
        {
            e.Handled = true;
        }
    }

    private void autoBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is EmployeeModel emp)
            ViewModel.SelectedEmployee = emp;

    }
}
