using System.Windows.Controls;

namespace ZamzamUiCompact.Views.Pages
{
    /// <summary>
    /// Interaction logic for CitiesPage.xaml
    /// </summary>
    public partial class CitiesPage: INavigableView<CitiesViewModel>
    {
        public CitiesViewModel ViewModel { get; }
        public CitiesPage(CitiesViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = ViewModel;

            InitializeComponent();
        }


        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var dg = (Wpf.Ui.Controls.DataGrid)sender;
            var row = dg.SelectedItem;
        }

        private void AutoVillageBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            if(args.SelectedItem is VillageModel vilg)
            {
                ViewModel.VillageViewModel.SearchVillage = vilg;
                ViewModel.VillageViewModel.FillSearchedVillage();
            }
        }

    }
}
