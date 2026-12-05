using Dream.Application.DTOs.V1;
using Dream.Domain.V1.Entites;
using MediatR;

namespace Dream.Application.Features.V1.Sales.Handlers;

public record CreateInstallmentSaleOrderCommand : IRequest<InstallmentedSaleOrder>
{
    public Customer Customer { get; set; } = new();
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
    public Guid[]? SalesTeam { get; set; }
    public Guid EmployeeId { get; set; }
    public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }

}
internal class CreateInstallmentSaleOrderCommandHandler : IRequestHandler<CreateInstallmentSaleOrderCommand, InstallmentedSaleOrder>
{
    public Task<InstallmentedSaleOrder> Handle(CreateInstallmentSaleOrderCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}