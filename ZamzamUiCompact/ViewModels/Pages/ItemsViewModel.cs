namespace ZamzamUiCompact.ViewModels.Pages;

public partial class ItemsViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : BaseValidator
{
    const string ItemController = "Product";

    [ObservableProperty]
    Guid productId;

    [Required]
    [MaxLength(50)]
    [ObservableProperty]
    string _productName = string.Empty;

    [Required]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    [ObservableProperty]
    decimal _purchasingPrice;

    [Required]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    [ObservableProperty]
    decimal _sellingCashPrice;

    [Required]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    [ObservableProperty]
    decimal _installmentPrice;

    [ObservableProperty]
    decimal _installmentValue;
    [ObservableProperty] int _balance;

    [ObservableProperty] string? _createdBy;
    [ObservableProperty] DateTime _createdOn;
    [ObservableProperty] string? _updatedBy;
    [ObservableProperty] DateTime _updatedOn;
    [ObservableProperty] ProductModel _product = new();
    [ObservableProperty] ObservableCollection<ProductModel> _Products = [];

    [ObservableProperty] ObservableCollection<CategoryModel> _categories = [];
    [ObservableProperty] CategoryModel _category = new();

    [RelayCommand]
    public async Task AddItemAsync()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        FillItemProperty();
        ProductModel? checkedItem = Products.FirstOrDefault(x => x.ProductName == Product.ProductName);
        if(Product.ProductName == checkedItem?.ProductName)
        {
            Validate("هذا الصنف مسجل من قبل", "Error", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد اضافة الصنف {Product.ProductName}؟",
            Title = "حذف صنف",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        Result<ProductModel>? result = await unitOfWork.Service<ProductModel>().AddAsync(ItemController, Product);
        if(result.Succeeded)
        {
            ProductModel? itm = result.Data;
            Products.Add(itm);
            Validate(result.Message, "Success", InfoBarSeverity.Success);
            return;
        } else
            Validate("Error", "Error", InfoBarSeverity.Error);


    }

    [RelayCommand]
    public async Task UpdateItemAsync()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }

        if(Product is null || Product.ProductId != Guid.Empty)
        {
            ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
            {
                Content = $"هل تريد تعديل الصنف {Product.ProductName}؟",
                Title = "تعديل صنف",
                PrimaryButtonText = "نعم",
                CloseButtonText = "الغاء",
            });
            if(!cmd.HasFlag(ContentDialogResult.Primary)) return;
            FillItemProperty();
            Result<ProductModel>? result = await unitOfWork.Service<ProductModel>().UpdateAsync(ItemController, Product);
            if(result.Succeeded)
            {
                Message = result.Message;
                int index = Products.IndexOf(Products.FirstOrDefault(x => x.ProductId == Product.ProductId));
                List<ProductModel>? newList = [.. Products];
                newList.RemoveAt(index);
                newList.Insert(index, Product);
                Products.Clear();
                Products = new ObservableCollection<ProductModel>(newList);
                Validate(result.Message, "Success", InfoBarSeverity.Success);
            } else
            {
                Validate(result.Message, "Error", InfoBarSeverity.Error);
            }
        } else
            Validate("يجب اختيار صنف للتعديل", "Warning", InfoBarSeverity.Warning);
    }

    [RelayCommand]
    public async Task RemoveItemAsync()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد حذف الصنف {Product.ProductName}؟",
            Title = "حذف صنف",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;


        if(Product != null)
        {
            Result<int>? result = await unitOfWork.Service<ProductModel>().DeleteAsync($"{ItemController}/{Product.ProductId}");
            if(result.Succeeded)
            {
                Message = result.Message;
                var index = Products.IndexOf(Products.FirstOrDefault(x => x.ProductId == Product.ProductId)!);
                if(index > -1) Products.RemoveAt(index);
                Validate(result.Message, "Success", InfoBarSeverity.Success);
            } else
                Validate(result.Message, "Error", InfoBarSeverity.Error);
        } else
            Validate("يجب اختيار صنف للحذف", "Warning", InfoBarSeverity.Warning);
    }

    [RelayCommand]
    public async Task<List<ProductModel>> GetAllItemsAsync()
    {
        Result<List<ProductModel>>? items = await unitOfWork.Service<ProductModel>().GetAllAsync(ItemController);
        if(items.Succeeded)
        {
            Products = new ObservableCollection<ProductModel>(items.Data);
        }
        return [];
    }

    [RelayCommand]
    public void FillText()
    {
        if(Product == null) return;
        ProductId = Product.ProductId;
        ProductName = Product.ProductName;
        Category = Categories.First(x => x.CategoryId == Product.CategoryId);
        PurchasingPrice = Product.PurchasingPrice;
        SellingCashPrice = Product.SellingCashPrice;
        InstallmentPrice = Product.InstallmentPrice;
        InstallmentValue = Product.InstallmentValue;
        Balance = Product.Balance;
    }

    [RelayCommand]
    public void FillItemProperty()
    {
        Product.ProductId = ProductId == Guid.Empty ? Guid.Empty : ProductId;
        Product.ProductName = ProductName;
        Product.CategoryId = Category?.CategoryId != Guid.Empty ? Category.CategoryId : Guid.Empty;
        Product.PurchasingPrice = PurchasingPrice;
        Product.SellingCashPrice = SellingCashPrice;
        Product.InstallmentPrice = InstallmentPrice;
        Product.InstallmentValue = InstallmentValue;
        Product.Balance = Balance;
    }

    [RelayCommand]
    public async Task GetGategories()
    {
        Result<List<CategoryModel>>? categoryModel = await unitOfWork.Service<CategoryModel>().GetAllAsync($"{ItemController}/GetAllCategories");
        if(categoryModel.Succeeded)
        {
            Categories = new ObservableCollection<CategoryModel>(categoryModel.Data);
        }
    }

}
