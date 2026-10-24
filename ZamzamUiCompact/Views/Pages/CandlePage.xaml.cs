namespace ZamzamUiCompact.Views.Pages;
/// <summary>
/// Interaction logic for CandlePage.xaml
/// </summary>
public partial class CandlePage: INavigableView<CandleViewModel>
{
    public CandleViewModel ViewModel { get; }
    public CandlePage(CandleViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

}
