using FluentValidation;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.Sales;
public class CustomerInstallmentDto
{
    public Guid EntityId { get; set; }
    public int CustomerId { get; set; } 
    public Guid CustomerGuid { get; set; }
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    bool IsFinished { get; set; } = false;

   public static explicit operator CustomerInstallmentDto(CustomerInstallment entity)
    {
        return new CustomerInstallmentDto
        {
            EntityId = entity.EntityId,
            CustomerId = entity.CustomerId,
            CustomerGuid = entity.CustomerGuid,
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
            RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("CustomerId must be greater than 0.");
            RuleFor(x => x.Balance).GreaterThanOrEqualTo(0).WithMessage("Balance must be greater than or equal to 0.");
            RuleFor(x => x.InstalmentValue).GreaterThanOrEqualTo(0).WithMessage("InstalmentValue must be greater than or equal to 0.");
        }
    }
}
