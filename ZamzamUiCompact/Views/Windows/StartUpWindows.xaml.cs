namespace ZamzamUiCompact.Views.Windows;

public partial class StartUpWindows
{

    public StartUpWindowViewModel ViewModel { get; }
    public StartUpWindows(StartUpWindowViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = ViewModel;
        InitializeComponent();
    }

}
