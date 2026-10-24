namespace ZamzamUiCompact.Views.Windows
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow: FluentWindow
    {
        public LoginWindowViewModel ViewModel { get; }
        public LoginWindow(LoginWindowViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = ViewModel;
            //Application.Current.MainWindow = this;

            SystemThemeWatcher.Watch(this);

        }
    }
}
