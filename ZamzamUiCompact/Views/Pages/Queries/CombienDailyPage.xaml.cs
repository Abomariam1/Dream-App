using ZamzamUiCompact.ViewModels.Pages.Queries;

namespace ZamzamUiCompact.Views.Pages.Queries
{
    /// <summary>
    /// Interaction logic for CombienDailyPage.xaml
    /// </summary>
    public partial class CombienDailyPage: INavigableView<CollectorDailyCombienationQueryViewModel>
    {
        public CollectorDailyCombienationQueryViewModel ViewModel { get; set; }
        public CombienDailyPage(CollectorDailyCombienationQueryViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
        }
    }
}
