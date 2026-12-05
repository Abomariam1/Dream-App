using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Customers.Commands.Update;

public record UpdateCustomerCommand : IRequest<Result<CustomerDto>>
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string? Notes { get; set; } = string.Empty;
    public bool IsProplem { get; set; } = false;
    public bool IsBlackList { get; set; } = false;
    public Guid VillageId { get; set; }
    public Guid? UpdatedBy { get; set; } = Guid.Empty;
}
internal class UpdateCustomerCommanHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCustomerCommand, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        Customer cust = await unitOfWork.Repository<Customer>().GetByIdAsync(request.CustomerId);
        if(cust == null)
        {
            return Result<CustomerDto>.Failure("Customer not found");
        } else
        {
            cust.Name = request.CustomerName;
            cust.Phone1 = request.Phone1;
            cust.Phone2 = request.Phone2;
            cust.Address1 = request.Address1;
            cust.Address2 = request.Address2;
            cust.NationalCardId = request.NationalCardId;
            cust.Notes = request.Notes;
            cust.IsProplem = request.IsProplem;
            cust.IsBlackList = request.IsBlackList;
            cust.VillageId = request.VillageId;
            cust.UpdatedBy = request.UpdatedBy;

            Customer? updated = await unitOfWork.Repository<Customer>().UpdateAsync(cust);
            updated.AddDomainEvent(new UpdateCustomerEvent(updated));
            var count = await unitOfWork.Save(cancellationToken);
            return count > 0 ? await Result<CustomerDto>.SuccessAsync((CustomerDto)updated, $"تم تعديل العميل {updated.Name}  بنجاح...")
                : await Result<CustomerDto>.FailureAsync($"فشل في تعديل العميل {cust.Name}!!!!");
        }


    }
}
