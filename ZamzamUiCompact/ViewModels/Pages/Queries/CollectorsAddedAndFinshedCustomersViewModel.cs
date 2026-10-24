using ZamzamUiCompact.Models.Pivots;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class CollectorsAddedAndFinshedCustomersViewModel(IUnitOfWork unitOfWork) : BaseValidator
{
    [ObservableProperty]
    private List<CollectorAddedAndFinshedItemsModel> _collectorsAddedAndFinshedItems = [];

    [RelayCommand]
    public async Task RefreshData()
    {
        var result = await unitOfWork.Service<CollectorAddedAndFinshedItemsModel>().GetAllAsync($"Installment/GetAddedAndFinished");

        if(result.Succeeded)
        {
            CollectorsAddedAndFinshedItems = result.Data!;
        } else
            Validate(result.Message, "خطاء", InfoBarSeverity.Error);
    }
}
