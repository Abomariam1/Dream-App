using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using ZamzamUiCompact.Models.DashBoard;
using ZamzamUiCompact.Models.Pivots;
namespace ZamzamUiCompact.ViewModels.Pages;

public partial class DashboardViewModel(IUnitOfWork unitOfWork, ISnackbarService snackbar) : BaseValidator
{
    private const string DashBoardController = "DashBoard";

    [ObservableProperty]
    private ObservableCollection<Top10ProductsModel> _top10ProductsList = [];

    [ObservableProperty]
    private ISeries[] _series = [];
    [ObservableProperty]
    private Axis[] _xAxes = [];
    [ObservableProperty]
    private Axis[] _yAxes = [];
    [ObservableProperty]
    private string _chartTitle = $"اكثر 10 منتجات مبيعا في {DateTime.Now.Year}";

    [RelayCommand]
    public void ChartBuild()
    {
        // Sample data - replace with your actual data


        Series =
        [
            new RowSeries<Top10ProductsModel>
            {
                Name = "Top 10 Products",
                Values = Top10ProductsList,
                MaxBarWidth = 50,
                ShowDataLabels = true,
                Stroke = new SolidColorPaint(SKColors.DarkCyan, 1),                    // Optional: remove border
                Fill = new SolidColorPaint(SKColors.DodgerBlue), // Customize color
                DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                DataLabelsSize = 14,
                DataLabelsPosition = DataLabelsPosition.Middle, // or Middle / Start
                //DataLabelsFormatter = point => $"{point.Coordinate.PrimaryValue:N0}", // Show quantity sold as label
                Mapping = (Top10ProductsModel product, int point) =>
                {
                    // QuantitySold determines the length of the bar (X axis)
                    return new Coordinate( product.Rank,product.QuantitySold);
                }
            }];

        // Y-axis shows Product Names
        YAxes =
        [
            new Axis
            {
                Labels = [.. Top10ProductsList.Select(p => p.ProductName)],
                Position = AxisPosition.Start,
                LabelsRotation = 0,
                // Optional styling
                TextSize = 14,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
            }
        ];

        // X-axis shows quantities
        XAxes = new Axis[]
        {
            new Axis
            {
                Labeler = value => value.ToString(), // Format numbers nicely
                TextSize = 13,
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
            }
        };
    }

    [RelayCommand]
    private async Task GetTop10Products()
    {
        var top10 = await unitOfWork.Service<Top10ProductsModel>().GetAllAsync($"{DashBoardController}/GetTop10Products");
        if(top10.Succeeded)
        {
            var sortedData = top10.Data!.OrderBy(p => p.QuantitySold).ToList();
            Top10ProductsList.Clear();
            for(int i = 0; i < sortedData.Count; i++)
            {
                sortedData[i].Rank = i;
                Top10ProductsList.Add(sortedData[i]);
            }
        } else
            Validate(top10.Message, "خطاء", InfoBarSeverity.Error);

        ChartBuild();
    }

    [RelayCommand]
    public async Task RefreshData()
    {
        var result = await unitOfWork.Service<CollectorAddedAndFinshedItemsModel>().GetAllAsync($"Installment/GetAddedAndFinished");

        if(result.Succeeded)
        {
        } else
            Validate(result.Message, "خطاء", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public void SnacbarShow()
    {
        snackbar.Show(title: "SnackBar Test", "this is snack bar", ControlAppearance.Success);

    }


}
