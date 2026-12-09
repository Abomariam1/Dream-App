using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Customers;

public class CustomerInstallmentBalanceModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public bool IsFinished { get; set; }
    public List<ProductInstalmentModel> ProductInstallments { get; set; } = [];

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not CustomerInstallmentBalanceModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return Id == other.Id;
        //&& CustomerId == other.CustomerId
        //&& CustomerName == other.CustomerName
        //&& Balance == other.Balance
        //&& InstalmentValue == other.InstalmentValue
        //&& IsFinished == other.IsFinished;

    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }

    public static implicit operator CustomerInstallmentBalanceModel(ObservableCollection<CustomerInstallmentBalanceModel> v)
    {
        throw new NotImplementedException();
    }
}

