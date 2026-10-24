namespace ZamzamUiCompact.ViewModels.Pages;

public partial class ItemsViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService) : BaseValidator
{
    const string ItemController = "Item";

    [ObservableProperty]
    int _itemId;

    [Required]
    [MaxLength(50)]
    [ObservableProperty]
    string _itemName = string.Empty;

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
    [ObservableProperty] ItemModel _item = new();
    [ObservableProperty] ObservableCollection<ItemModel> _items = [];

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
        ItemModel? checkedItem = Items.FirstOrDefault(x => x.ItemName == Item.ItemName);
        if(Item.ItemName == checkedItem?.ItemName)
        {
            Validate("هذا الصنف مسجل من قبل", "Error", InfoBarSeverity.Error);
            return;
        }

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد اضافة الصنف {Item.ItemName}؟",
            Title = "حذف صنف",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        Result<ItemModel>? result = await unitOfWork.Service<ItemModel>().AddAsync(ItemController, Item);
        if(result.Succeeded)
        {
            ItemModel? itm = result.Data;
            Items.Add(itm);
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

        if(Item is null || Item.ItemId > 0)
        {
            ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
            {
                Content = $"هل تريد تعديل الصنف {Item.ItemName}؟",
                Title = "تعديل صنف",
                PrimaryButtonText = "نعم",
                CloseButtonText = "الغاء",
            });
            if(!cmd.HasFlag(ContentDialogResult.Primary)) return;
            FillItemProperty();
            Result<ItemModel>? result = await unitOfWork.Service<ItemModel>().UpdateAsync(ItemController, Item);
            if(result.Succeeded)
            {
                Message = result.Message;
                int index = Items.IndexOf(Items.FirstOrDefault(x => x.ItemId == Item.ItemId));
                List<ItemModel>? newList = [.. Items];
                newList.RemoveAt(index);
                newList.Insert(index, Item);
                Items.Clear();
                Items = new ObservableCollection<ItemModel>(newList);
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
            Content = $"هل تريد حذف الصنف {Item.ItemName}؟",
            Title = "حذف صنف",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;


        if(Item != null)
        {
            Result<int>? result = await unitOfWork.Service<ItemModel>().DeleteAsync($"{ItemController}/{Item.ItemId}");
            if(result.Succeeded)
            {
                Message = result.Message;
                var index = Items.IndexOf(Items.FirstOrDefault(x => x.ItemId == Item.ItemId)!);
                if(index > -1) Items.RemoveAt(index);
                Validate(result.Message, "Success", InfoBarSeverity.Success);
            } else
                Validate(result.Message, "Error", InfoBarSeverity.Error);
        } else
            Validate("يجب اختيار صنف للحذف", "Warning", InfoBarSeverity.Warning);
    }

    [RelayCommand]
    public async Task<List<ItemModel>> GetAllItemsAsync()
    {
        Result<List<ItemModel>>? items = await unitOfWork.Service<ItemModel>().GetAllAsync(ItemController);
        if(items.Succeeded)
        {
            Items = new ObservableCollection<ItemModel>(items.Data);
        }
        return [];
    }

    [RelayCommand]
    public void FillText()
    {
        if(Item == null) return;
        ItemId = Item.ItemId;
        ItemName = Item.ItemName;
        Category = Categories.First(x => x.CategoryId == Item.CategoryId);
        PurchasingPrice = Item.PurchasingPrice;
        SellingCashPrice = Item.SellingCashPrice;
        InstallmentPrice = Item.InstallmentPrice;
        InstallmentValue = Item.InstallmentValue;
        Balance = Item.Balance;
    }

    [RelayCommand]
    public void FillItemProperty()
    {
        Item.ItemId = ItemId == 0 ? 0 : ItemId;
        Item.ItemName = ItemName;
        Item.CategoryId = Category?.CategoryId > 0 ? Category.CategoryId : 0;
        Item.PurchasingPrice = PurchasingPrice;
        Item.SellingCashPrice = SellingCashPrice;
        Item.InstallmentPrice = InstallmentPrice;
        Item.InstallmentValue = InstallmentValue;
        Item.Balance = Balance;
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
