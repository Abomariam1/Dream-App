using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries;

public partial class SalesRepresentativeQueryPage: INavigableView<SalesRepresentativeQueryViewModel>
{
    public SalesRepresentativeQueryViewModel ViewModel { get; }
    public SalesRepresentativeQueryPage(SalesRepresentativeQueryViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }
}
