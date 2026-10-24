using MediatR;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Customers.Commands.Create;

public record CreateCustomerCommand : IRequest<Result<CustomerDto>>
{
    public string CustomerName { get; set; } = "عميل افتراضي";
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string? Notes { get; set; } = string.Empty;
    public int VillageId { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
}
internal class CreateCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateCustomerCommand, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var village = await unitOfWork.Repository<Village>().GetByIdAsync(request.VillageId);
        var cust = new Customer()
        {
            EntityId = Guid.CreateVersion7(),
            Name = request.CustomerName,
            Phone1 = request.Phone1,
            Phone2 = request.Phone2,
            Address1 = request.Address1,
            Address2 = request.Address2,
            NationalCardId = request.NationalCardId,
            Notes = request.Notes,
            VillageId = request.VillageId,
            VillageGuid = village.EntityId,
            CreatedBy = request.CreatedBy
        };
        Customer? added = await unitOfWork.Repository<Customer>().AddAsync(cust);
        added.AddDomainEvent(new CreatedCustomerEvent(added));
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<CustomerDto>.SuccessAsync((CustomerDto)added, $"تم اضاقة العميل {added.Name}...")
            : await Result<CustomerDto>.FailureAsync("فشل في اضافة العميل");
    }
}
