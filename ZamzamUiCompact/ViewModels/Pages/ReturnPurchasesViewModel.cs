using ZamzamUiCompact.Models.Lite;
using ZamzamUiCompact.ViewModels.Pages.Common;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class ReturnPurchasesViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : OrderViewModel
{
    const string RePurchaseController = "ReturnPurchase";
    const string purchaseController = "Purchase";
    const string purchasesList = "GetSuppInvIdList";
    const string supplierController = "Supplier";
    const string employeeController = "Employee";
    const string ItemController = "Item";


    [ObservableProperty]
    int _purchaseId; //رقم فاتورة الشراء

    [ObservableProperty]
    int _suppInvID; // رقم فاتورة المورد

    [ObservableProperty] string _resoneForReturn = string.Empty;

    [ObservableProperty] SupplierModel _supplier = new();
    [ObservableProperty] ObservableCollection<SupplierModel> _suppliers = [];


    [ObservableProperty] PurchaseModel _purchase = new();

    [ObservableProperty] PurchasesInvSuppModel _purchasesInv = new();
    [ObservableProperty] ObservableCollection<PurchasesInvSuppModel> _purchasesList = [];

    #region Interface Methods
    [RelayCommand]
    public async Task GetAll()
    {
        List<SupplierModel>? suppliers = await GetSuppliers();
        Suppliers = new ObservableCollection<SupplierModel>(suppliers);
        if(suppliers.Count == 0)
            Validate("لايوجد موردين", "Error", InfoBarSeverity.Error);

        List<EmployeeLiteModel> employees = await GetEmployees();
        Employees = new ObservableCollection<EmployeeLiteModel>(employees);
        if(employees.Count == 0)
            Validate("لايوجد موظفين", "Error", InfoBarSeverity.Error);

        //List<ProductModel> items = await GetItems();
        //Items = new ObservableCollection<ProductModel>(items);

        List<PurchasesInvSuppModel> invSuppModels = await GetPurchasesList();
        PurchasesList = new ObservableCollection<PurchasesInvSuppModel>(invSuppModels);
        if(invSuppModels.Count == 0)
            Validate("لايوجد في الفاتورة", "Error", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public async Task FillComponents()
    {
        Purchase = await GetPurchase(PurchasesInv.PurchaseId);
        if(Purchase != null && Purchase.Details != null)
        {
            ProductLite item = new();
            Products.Clear();
            Purchase.Details.ForEach(x =>
            {
                item.ProductId = x.ProductId;
                item.ProductName = x.ProductName!;
                Products.Add(item);
            }
            );
        } else
            Validate("لم يتم ايجاد الفاتورة", "Error", InfoBarSeverity.Error);

    }

    [RelayCommand]
    public void AddReturnOrderDetails()
    {
        int qt = Purchase.Details!.Single(x => x.ProductId == Product.ProductId).Quantity;
        decimal prc = Purchase.Details!.Single(x => x.ProductId == Product.ProductId).Price;
        if(Quantity > qt)
        {
            Validate($" الكمية المرتجعة اكبر من الكمية في الفاتورة, اقصي كمية هي {qt}", "Error", InfoBarSeverity.Error);
            return;
        }
        if(Price > prc)
        {
            Validate($" سعر المرتجع اكبر من سعر الفاتورة, اعلى سعر هو {prc}", "Error", InfoBarSeverity.Error);
            return;

        }

        OrderDetailsModel? item = OrderDetails.FirstOrDefault(x => x.ProductId == Product.ProductId);
        if(item == null)
        {
            OrderDetail.ProductId = Product.ProductId;
            OrderDetail.ProductName = Product.ProductName;
            OrderDetail.Quantity = Quantity;
            OrderDetail.Price = Price;
            OrderDetail.Discount = Discount;
            OrderDetail.Total = Total;
            OrderDetails.Add(OrderDetail);
            CalcPrices();
        } else
            Validate("لايمكن اضافة الصنف مرتين", "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public void RemoveRow(OrderDetailsModel detail)
    {
        OrderDetails.Remove(detail);
        CalcPrices();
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
            Title = "اضافة فاتورة مرتجع مشتريات",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;


        ReturnPurchaseModel returnPurchase = new()
        {
            PurchaseId = PurchasesInv.PurchaseId,
            SuppInvID = PurchasesInv.SuppInvID,
            ResonForReturn = ResoneForReturn,
            OrderDate = OrderDate,
            TotalPrice = TotalPrice,
            TotalDiscount = TotalDiscount,
            TotalPayed = TotalPayed,
            TotalRemaining = TotalRemaining,
            Details = [.. OrderDetails],
            EmployeeId = Employee.EmployeeId,
            InvoiceType = InvoceType,
            SupplierId = Purchase.SupplierId,
        };
        Result<ReturnPurchaseModel>? result = await unitOfWork.Service<ReturnPurchaseModel>().SendPostRequst(RePurchaseController, returnPurchase);
        if(result.Succeeded)
        {
            Validate(result.Message, "Success", InfoBarSeverity.Success);
            return;
        }
        Validate(result.Message, "Error", InfoBarSeverity.Error);

        //Result<List<PurchaseModel>>? supps = await unitOfWork.Service<PurchaseModel>().GetAllAsync(purchaseController);


    }



    #endregion

    #region Private Methods
    private async Task<List<SupplierModel>> GetSuppliers()
    {
        Result<List<SupplierModel>>? result = await unitOfWork.Service<SupplierModel>()
            .GetAllAsync(supplierController);
        if(!result.Succeeded)
            return [];
        return result.Data;
    }

    private async Task<List<EmployeeLiteModel>> GetEmployees()
    {
        Result<List<EmployeeLiteModel>>? result = await unitOfWork.Service<EmployeeLiteModel>()
            .GetAllAsync($"{employeeController}/getallLite");
        if(!result.Succeeded)
            return [];
        return result.Data;
    }

    private async Task<List<ProductModel>> GetItems()
    {
        Result<List<ProductModel>>? result = await unitOfWork.Service<ProductModel>()
            .GetAllAsync(ItemController);
        if(!result.Succeeded)
            return [];
        return result.Data;
    }

    private async Task<List<PurchasesInvSuppModel>> GetPurchasesList()
    {
        Result<List<PurchasesInvSuppModel>>? result = await unitOfWork.Service<PurchasesInvSuppModel>()
            .GetAllAsync($"{purchaseController}/{purchasesList}");
        if(!result.Succeeded)
            return [];
        return result.Data;
    }

    private async Task<PurchaseModel> GetPurchase(Guid purchaseNum)
    {
        Result<PurchaseModel> result = await unitOfWork.Service<PurchaseModel>()
            .GetByIdAsync($"{purchaseController}/{purchaseNum}");
        if(!result.Succeeded)
            return new PurchaseModel();
        return result.Data;
    }
    #endregion
}
