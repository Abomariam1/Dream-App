namespace ZamzamUiCompact.Views.Pages
{
    /// <summary>
    /// Interaction logic for StokePage.xaml
    /// </summary>
    public partial class StokePage: INavigableView<StokViewModel>
    {
        public StokViewModel ViewModel { get; set; }
        public StokePage(StokViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
        }
    }
}
