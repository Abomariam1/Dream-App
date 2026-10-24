namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for SalesInstallments.xaml
/// </summary>
public partial class SalesInstallments: INavigableView<SalesInstallmentsViewModel>
{
    public SalesInstallmentsViewModel ViewModel { get; }
    public SalesInstallments(SalesInstallmentsViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

}
