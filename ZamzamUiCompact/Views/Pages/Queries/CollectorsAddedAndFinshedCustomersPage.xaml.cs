namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for CollectorsAddedAndFinshedCustomers.xaml
/// </summary>
public partial class CollectorsAddedAndFinshedCustomersPage : INavigableView<CollectorsAddedAndFinshedCustomersViewModel>
{
    public CollectorsAddedAndFinshedCustomersViewModel ViewModel { get; }
    public CollectorsAddedAndFinshedCustomersPage(CollectorsAddedAndFinshedCustomersViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

}
