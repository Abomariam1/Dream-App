using ZamzamUiCompact.Models.Customers;

namespace ZamzamUiCompact.ViewModels.Pages.CustomerProplems;
public partial class CustomerProplemViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    const string customerController = "Customer";

    [ObservableProperty] CustomerLiteModel _customer = new();
    [ObservableProperty] ObservableCollection<CustomerLiteModel> _customers = [];


    [RelayCommand]
    public async Task GetCustomerProplems()
    {
        Result<List<CustomerLiteModel>>? result = await unitOfWork.Service<CustomerLiteModel>().GetAllAsync($"{customerController}/getCustomersLite");
        if(!result.Succeeded)
        {
            Validate("فشل في جلب بيانات العملاء", "Error", InfoBarSeverity.Error);
        }
        Customers = [.. result.Data.OrderBy(x => x.CustomerName)];

    }

}

