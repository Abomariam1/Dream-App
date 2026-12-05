using ZamzamUiCompact.Models.Candle;
using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class CandleViewModel(IUnitOfWork unitOfWork, ISnackbarService snackbar) : BaseValidator
{
    private readonly string CandleController = "Candle";
    private readonly string itemController = "Item";
    private readonly string filterCandlesController = "FilterCandles";

    [ObservableProperty]
    [Required]
    [MaxLength(50, ErrorMessage = "لا يزيد اسم الشمعة عن 50 حرف")]
    string _candleName = string.Empty;

    [Required]
    [ObservableProperty] byte _candleType = 0;

    [Required]
    [ObservableProperty]
    int _lifeExpectancy;

    [Required]
    [ObservableProperty]
    decimal _purchasePrice;

    [Required]
    [ObservableProperty]
    decimal _sellingPrice;

    [ObservableProperty]
    CandleModle _candle = new();
    [ObservableProperty] ObservableCollection<CandleModle> _candles = [];

    [ObservableProperty]
    CandleModle _candleToItem = new();

    [ObservableProperty] ProductLite _item = new();
    [ObservableProperty] ObservableCollection<ProductLite> _items = [];

    [ObservableProperty]
    ObservableCollection<CandleModle> _ItemCandles = [];

    [ObservableProperty]
    CandleModle _ItemCandle = new();


    [RelayCommand]
    public async Task AddCandle()
    {
        if(LifeExpectancy == 0)
        {
            Validate("يجب وضع فترة صلاحية", "خطاء", InfoBarSeverity.Error);
            return;
        }
        if(PurchasePrice == 0)
        {
            Validate("يجب وضع سعر الشراء", "خطاء", InfoBarSeverity.Error);
            return;
        }
        if(SellingPrice == 0)
        {
            Validate("يجب وضع سعر البيع", "خطاء", InfoBarSeverity.Error);
            return;
        }
        CandleModle? candle = new()
        {
            CandelType = CandleType,
            CandleName = CandleName,
            LifeExpectancy = LifeExpectancy,
            PurchasePrice = PurchasePrice,
            SellingPrice = SellingPrice,
        };

        Result<CandleModle>? result = await unitOfWork.Service<CandleModle>().AddAsync(CandleController, candle);
        if(result.Succeeded)
        {
            await GetCandles();
        }
    }

    [RelayCommand]
    public async Task UpdateCandle()

    {
        if(Candle is null || Candle.CandleId == Guid.Empty) return;

        if(LifeExpectancy == 0)
        {
            Validate("يجب وضع فترة صلاحية", "خطاء", InfoBarSeverity.Error);
            return;
        }
        if(PurchasePrice == 0)
        {
            Validate("يجب وضع سعر الشراء", "خطاء", InfoBarSeverity.Error);
            return;
        }
        if(SellingPrice == 0)
        {
            Validate("يجب وضع سعر البيع", "خطاء", InfoBarSeverity.Error);
            return;
        }
        CandleModle? candle = new()
        {
            CandleId = Candle.CandleId,
            CandelType = CandleType,
            CandleName = CandleName,
            LifeExpectancy = LifeExpectancy,
            PurchasePrice = PurchasePrice,
            SellingPrice = SellingPrice,
        };

        Result<CandleModle>? result = await unitOfWork.Service<CandleModle>().UpdateAsync(CandleController, candle);
        if(result.Succeeded)
        {
            await GetCandles();
        }

    }

    [RelayCommand]
    public async Task DeleteCandle()

    {
        if(Candle is null || Candle.CandleId == Guid.Empty)
        {
            return;
        }

        Result<int>? result = await unitOfWork.Service<CandleModle>().DeleteAsync($"{CandleController}/{Candle.CandleId}");
        if(result.Succeeded)
        {

        }

    }

    [RelayCommand]
    public async Task GetCandles()
    {
        Result<List<CandleModle>>? result = await unitOfWork.Service<CandleModle>().GetAllAsync($"{CandleController}/getAll");
        if(result.Succeeded)
        {
            Candles = [.. result.Data!.OrderBy(x => x.CandelType)];
        }

    }

    [RelayCommand]
    public void FillText()
    {
        if(Candle is null) return;
        CandleName = Candle.CandleName;
        CandleType = Candle.CandelType;
        LifeExpectancy = Candle.LifeExpectancy;
        PurchasePrice = Candle.PurchasePrice;
        SellingPrice = Candle.SellingPrice;
    }

    [RelayCommand]
    public async Task GetItemModelsAsync()
    {
        if(Item is null) return;

        Result<List<ProductLite>>? result = await unitOfWork.Service<ProductLite>()
            .GetAllAsync($"{itemController}/LiteItems");
        if(!result.Succeeded)
        {
            Validate("فشل في جلب بيانات الاصناف", "Error", InfoBarSeverity.Error);
            return;
        }
        Items = new ObservableCollection<ProductLite>(result.Data
            .Where(x => x.ProductId == Item.ProductId)
            .OrderBy(x => x.ProductName));
    }

    [RelayCommand]
    public async Task GetFilterCandels()
    {
        if(Item == null || Item.ProductId == Guid.Empty) return;
        Result<List<CandleModle>>? result = await unitOfWork.Service<CandleModle>()
            .GetAllAsync($"{filterCandlesController}/GetByItemId/{Item.ProductId}");
        if(!result.Succeeded)
        {
            Validate("فشل في جلب بيانات الشموع", "Error", InfoBarSeverity.Error);
            ItemCandles = [];
            return;
        }
        ItemCandles = new ObservableCollection<CandleModle>(result.Data
            .OrderBy(x => x.CandelType));
    }

    [RelayCommand]
    public async Task AddItemCandle()
    {
        if(Item is null || CandleToItem is null) return;

        object itemCandle = new { FilterId = Item.ProductId, CandleToItem.CandleId };
        Result<int>? result = await unitOfWork.Service<CandleModle>()
            .PostObject(filterCandlesController, itemCandle);

        if(result.Succeeded)
        {
            await GetFilterCandels();
        } else
        {
            snackbar.Show("خطاء", result.Message, ControlAppearance.Danger);
        }
    }
}
