using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.Common;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class PurchaseViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : OrderViewModel
{
    const string purchaseController = "Purchase";
    const string supplierController = "Supplier";
    const string employeeController = "Employee";
    const string ProductController = "Product";

    [ObservableProperty]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    int _suppInvID;
    [ObservableProperty]
    [Required(ErrorMessage = "يجب اختيار مورد")]
    SupplierModel _supplier = new();
    [ObservableProperty] ObservableCollection<SupplierModel> _suppliers = [];

    [RelayCommand]
    public async Task GetAll()
    {
        await GetAllSuppliers();
        await GetAllemployees();
        await GetAllProducts();
    }

    [RelayCommand]
    public async Task AddInvoice()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        if(OrderDetails.Count <= 0)
            Validate("يجب اضافة اصناف اولا", "Error", InfoBarSeverity.Error);

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد اضافة فاتورة جديدة ؟",
            Title = "اضافة فاتورة مشتريات",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;


        PurchaseModel? purchase = new()
        {
            SuppInvID = SuppInvID,
            OrderDate = OrderDate,
            TotalPrice = TotalPrice,
            TotalDiscount = TotalDiscount,
            TotalPayed = TotalPayed,
            TotalRemaining = TotalRemaining,
            Details = [.. OrderDetails],
            EmployeeId = Employee.EmployeeId,
            InvoiceType = InvoceType,
            SupplierId = Supplier.SupplierId,
        };
        Result<PurchaseModel>? result = await unitOfWork.Service<PurchaseModel>().AddAsync(purchaseController, purchase);
        if(result.Succeeded)
        {

            Validate(result.Message, "Success", InfoBarSeverity.Success);
            return;
        }
        Validate(result.Message, "Error", InfoBarSeverity.Error);

        //Result<List<PurchaseModel>>? supps = await unitOfWork.Service<PurchaseModel>().GetAllAsync(purchaseController);


    }

    private async Task GetAllSuppliers()
    {
        Result<List<SupplierModel>>? supps = await unitOfWork.Service<SupplierModel>().GetAllAsync(supplierController);
        Suppliers = new ObservableCollection<SupplierModel>(supps.Data);
    }

    private async Task GetAllemployees()
    {
        Result<List<EmployeeLiteModel>>? emps = await unitOfWork.Service<EmployeeLiteModel>().GetAllAsync($"{employeeController}/getallLite");
        Employees = new ObservableCollection<EmployeeLiteModel>(emps.Data);
    }

    private async Task GetAllProducts()
    {
        Result<List<ProductLite>>? products = await unitOfWork.Service<ProductLite>().GetAllAsync($"{ProductController}/LiteProducts");
        Products = new ObservableCollection<ProductLite>(products.Data);
    }

}
