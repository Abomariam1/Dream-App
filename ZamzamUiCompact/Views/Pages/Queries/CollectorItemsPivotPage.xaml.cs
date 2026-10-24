using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for CollectorItemsPivotPage.xaml
/// </summary>
public partial class CollectorItemsPivotPage: INavigableView<CollectorItemsPivotViewModel>
{
    public CollectorItemsPivotViewModel ViewModel { get; }
    public CollectorItemsPivotPage(CollectorItemsPivotViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

}
