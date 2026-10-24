using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for ReturnSalesAgrigationsQueryPage.xaml
/// </summary>
public partial class ReturnSalesAgrigationsQueryPage: INavigableView<ReturnSalesAgrigationsQueryViewModel>
{
    public ReturnSalesAgrigationsQueryViewModel ViewModel { get; set; }
    public ReturnSalesAgrigationsQueryPage(ReturnSalesAgrigationsQueryViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }
}
