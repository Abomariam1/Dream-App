namespace ZamzamUiCompact.Views.Pages.Queries
{
    /// <summary>
    /// Interaction logic for AllCustomersDelayedPage.xaml
    /// </summary>
    public partial class AllCustomersDelayedPage: INavigableView<AllCustomerDelayedViewModel>
    {
        public AllCustomerDelayedViewModel ViewModel { get; }
        public AllCustomersDelayedPage(AllCustomerDelayedViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
        }

    }
}
