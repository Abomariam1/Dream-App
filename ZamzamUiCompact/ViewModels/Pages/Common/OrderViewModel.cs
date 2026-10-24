using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.ViewModels.Pages.Common;

public partial class OrderViewModel : BaseValidator
{
    // Order Details
    [ObservableProperty]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    [NotifyPropertyChangedFor(nameof(Total))]
    int _quantity;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Total))]
    decimal _price;

    [ObservableProperty]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    [NotifyPropertyChangedFor(nameof(Total))]
    decimal _discount;

    [ObservableProperty]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    [NotifyPropertyChangedFor(nameof(Total))]
    decimal _payed;
    public decimal Total => ((Quantity * Price) - Discount - Payed);

    [ObservableProperty] OrderDetailsModel _orderDetail = new();

    [ObservableProperty]
    ObservableCollection<OrderDetailsModel> _orderDetails = [];

    //----------------------------------------------------------------

    // Order
    [ObservableProperty] DateTime _orderDate = DateTime.Today;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsTotalPayedEnabled))]
    int _invoceType = 0; // نوع الفاتورة {كاش,اجل}و

    [ObservableProperty]
    [Required(ErrorMessage = "يجب اختيار الموظف المسؤول عن العملية")]
    EmployeeLiteModel _employee = new();

    [ObservableProperty] ObservableCollection<EmployeeLiteModel> _employees = [];

    [ObservableProperty] ItemLite _item = new();
    [ObservableProperty] ObservableCollection<ItemLite> _items = [];

    [ObservableProperty] decimal _totalPrice;

    [ObservableProperty] decimal _totalDiscount;

    [ObservableProperty] decimal _netPrice;

    [ObservableProperty] decimal _totalPayed;

    [ObservableProperty] decimal _totalRemaining;
    public bool IsTotalPayedEnabled => InvoceType > 0;


    [RelayCommand]
    public virtual void AddOrderDetails()
    {
        OrderDetailsModel? detail = OrderDetails.FirstOrDefault(x => x.ItemId == Item.ItemId);
        if(detail == null)
        {
            OrderDetail.ItemId = Item.ItemId;
            OrderDetail.ItemName = Item.ItemName;
            OrderDetail.Quantity = Quantity;
            OrderDetail.Price = Price;
            OrderDetail.Discount = Discount;
            OrderDetail.Payed = Payed;
            OrderDetail.Total = Total;
            OrderDetails.Add(OrderDetail);
            CalcPrices();
        } else
            Validate("لايمكن اضافة الصنف مرتين", "Error", InfoBarSeverity.Error);
    }

    [RelayCommand]
    public virtual void RemoveOrderDetail(OrderDetailsModel detail)
    {
        OrderDetails.Remove(detail);
        OrderDetail = detail;
        CalcPrices();
    }

    [RelayCommand]
    public void OnTotalDiscountChanged()
    {
        NetPrice = TotalPrice - TotalDiscount;
        TotalRemaining = IsTotalPayedEnabled ? NetPrice - TotalPayed : 0;
        OnTotalPayedChanged();
    }

    [RelayCommand]
    public void OnTotalPayedChanged()
    {
        NetPrice = TotalPrice - TotalDiscount;
        TotalRemaining = NetPrice - TotalPayed;
    }

    public void CalcPrices()
    {
        TotalPrice = OrderDetails.Sum(x => x.Total);
        NetPrice = TotalPrice - TotalDiscount;
        TotalPayed = IsTotalPayedEnabled ? TotalPayed : NetPrice;
        TotalRemaining = IsTotalPayedEnabled ? NetPrice - TotalPayed : 0;
    }
}
