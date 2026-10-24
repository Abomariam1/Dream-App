namespace ZamzamUiCompact.Models.Customers;
public class CustomerInstallmentBalanceModel : Model
{
    public int CustomerInstallmentId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public bool IsFinished { get; set; }
    public List<InstallmentModel> InstallmentsDto { get; set; } = [];

    public override bool Equals(object? obj)
    {
        if (obj == null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not CustomerInstallmentBalanceModel other) return false;
        if (ReferenceEquals(this, other)) return true;

        return CustomerInstallmentId == other.CustomerInstallmentId;
        //&& CustomerId == other.CustomerId
        //&& CustomerName == other.CustomerName
        //&& Balance == other.Balance
        //&& InstalmentValue == other.InstalmentValue
        //&& IsFinished == other.IsFinished;

    }
    public override int GetHashCode()
    {
        return HashCode.Combine(CustomerInstallmentId);
    }

    public static implicit operator CustomerInstallmentBalanceModel(ObservableCollection<CustomerInstallmentBalanceModel> v) => throw new NotImplementedException();
}

