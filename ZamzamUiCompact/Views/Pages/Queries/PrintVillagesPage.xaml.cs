using System.Runtime.Versioning;

namespace ZamzamUiCompact.Views.Pages.Queries;
/// <summary>
/// Interaction logic for PrintVillagesPage.xaml
/// </summary>
[SupportedOSPlatform("windows7.0")]
public partial class PrintVillagesPage: INavigableView<PrintVillagesViewModel>
{
    public PrintVillagesViewModel ViewModel { get; set; }
    public PrintVillagesPage(PrintVillagesViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }
}
