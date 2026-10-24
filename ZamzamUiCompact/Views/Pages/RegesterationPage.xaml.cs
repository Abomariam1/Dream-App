namespace ZamzamUiCompact.Views.Pages;

/// <summary>
/// Interaction logic for RegesterationPage.xaml
/// </summary>
public partial class RegesterationPage: INavigableView<RegesterationViewModel>
{
    public RegesterationViewModel ViewModel { get; }
    public RegesterationPage(RegesterationViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this;
        InitializeComponent();
    }

    private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        var selectedItem = args.SelectedItem;
        if(selectedItem is string suggestion)
        {
            // Set the text of the AutoSuggestBox to the selected suggestion
            sender.Text = suggestion;
            ViewModel.Permission = suggestion;
        }

    }
}
