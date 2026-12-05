using Dream.Domain.V1.Entites;
using FluentValidation;

namespace Dream.Application.DTOs.V1.Sales;

public class CustomerInstallmentDto
{
    public Guid CustomerId { get; set; }
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    bool IsFinished { get; set; } = false;

    public static explicit operator CustomerInstallmentDto(CustomerInstallment entity)
    {
        return new CustomerInstallmentDto
        {
            CustomerId = entity.CustomerId,
            Balance = entity.Balance,
            InstalmentValue = entity.InstalmentValue,
            IsFinished = entity.IsFinished
        };
    }

    public static explicit operator CustomerInstallmentDto(List<InstallmentedSaleOrder> v) => throw new NotImplementedException();

    class CustomerInstallmentDtoValidator : AbstractValidator<CustomerInstallmentDto>
    {
        public CustomerInstallmentDtoValidator()
        {
            RuleFor(x => x.CustomerId).NotEqual(Guid.Empty).WithMessage("CustomerId must be a valid GUID.");
            RuleFor(x => x.Balance).GreaterThanOrEqualTo(0).WithMessage("Balance must be greater than or equal to 0.");
            RuleFor(x => x.InstalmentValue).GreaterThanOrEqualTo(0).WithMessage("InstalmentValue must be greater than or equal to 0.");
        }
    }
}
