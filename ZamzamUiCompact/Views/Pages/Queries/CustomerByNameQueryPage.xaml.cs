using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries
{
    public partial class CustomerByNameQueryPage: INavigableView<CustomerByNameQueryViewModel>
    {
        public CustomerByNameQueryViewModel ViewModel { get; set; }
        public CustomerByNameQueryPage(CustomerByNameQueryViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
        }
    }
}
