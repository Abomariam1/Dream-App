using ZamzamUiCompact.ViewModels.Pages.CustomerProplems;

namespace ZamzamUiCompact.Views.Pages.CustomerProplems;
/// <summary>
/// Interaction logic for CustomerProplemPage.xaml
/// </summary>
public partial class CustomerProplemPage: INavigableView<CustomerProplemViewModel>
{
    public CustomerProplemViewModel ViewModel { get; }
    public CustomerProplemPage(CustomerProplemViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

}
