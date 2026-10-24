using ZamzamUiCompact.Models.Queries;

namespace ZamzamUiCompact.ViewModels.Pages.Queries;

public partial class CustomerByNameQueryViewModel(IUnitOfWork unitOfWork): BaseValidator
{
    const string customerController = "Customer";
    [ObservableProperty] string _customerName = string.Empty;
    [ObservableProperty] CustomerQueryModel _customer = new();
    [ObservableProperty] ObservableCollection<CustomerQueryModel> _customerCollection = [];
    [ObservableProperty] int _count = 0;

    [RelayCommand]
    public async Task GetCustmersConatians()
    {
        if(string.IsNullOrEmpty(CustomerName)) return;
        Result<List<CustomerQueryModel>>? customers = await unitOfWork.Service<CustomerQueryModel>().GetAllAsync($"{customerController}/GetByContains/{CustomerName}");
        if(customers.Succeeded)
        {
            CustomerCollection = new ObservableCollection<CustomerQueryModel>(customers.Data);
            Count = CustomerCollection.Count;
        }
    }

}

