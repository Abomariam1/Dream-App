using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for CitiesCollectorpivot.xaml
/// </summary>
public partial class CitiesCollectorpivot: INavigableView<CitiesCollectorPivotViewModel>
{
    public CitiesCollectorPivotViewModel ViewModel { get; set; }
    public CitiesCollectorpivot(CitiesCollectorPivotViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is EmployeeLiteModel employee)
            ViewModel.Collector = employee;
    }
}
