using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Views.Pages;

public partial class CollectorVillagesPage: INavigableView<CollectorVillageViewModel>
{
    public CollectorVillageViewModel ViewModel { get; set; }
    public CollectorVillagesPage(CollectorVillageViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

    private async void AutoVillageBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if(args.SelectedItem is VillageLiteModel vilg)
        {
            ViewModel.SearchVillage = vilg;
            await ViewModel.FillSearchedVillage();
        }
    }
}
