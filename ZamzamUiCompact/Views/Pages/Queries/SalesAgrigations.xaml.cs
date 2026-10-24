using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for SalesAgrigations.xaml
/// </summary>
public partial class SalesAgrigations: INavigableView<SalesAgregationsViewModel>
{
    public SalesAgregationsViewModel ViewModel { get; set; }
    public SalesAgrigations(SalesAgregationsViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }
}
