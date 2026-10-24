using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.MaintenanceViewModels;

namespace ZamzamUiCompact.Views.Pages.MaintenacePages
{
    /// <summary>
    /// Interaction logic for PrintToMaintenancePage.xaml
    /// </summary>
    public partial class PrintToMaintenancePage: INavigableView<PrintToMaintenanceViewModel>
    {
        public PrintToMaintenanceViewModel ViewModel { get; }

        public PrintToMaintenancePage(PrintToMaintenanceViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
        }

        private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            if(args.SelectedItem is VillageLiteModel village)
            {
                ViewModel.Village = village;
            }
        }
    }
}
