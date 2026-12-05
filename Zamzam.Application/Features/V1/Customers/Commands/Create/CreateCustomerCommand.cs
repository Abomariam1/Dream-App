using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Customers.Commands.Create;

public record CreateCustomerCommand : IRequest<Result<CustomerDto>>
{
    public string CustomerName { get; set; } = "عميل افتراضي";
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string? Notes { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
}
internal class CreateCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateCustomerCommand, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var village = await unitOfWork.Repository<Village>().GetByIdAsync(request.VillageId);
        var cust = new Customer()
        {
            Id = Guid.CreateVersion7(),
            Name = request.CustomerName,
            Phone1 = request.Phone1,
            Phone2 = request.Phone2,
            Address1 = request.Address1,
            Address2 = request.Address2,
            NationalCardId = request.NationalCardId,
            Notes = request.Notes,
            VillageId = request.VillageId,
            CreatedBy = request.CreatedBy
        };
        Customer? added = await unitOfWork.Repository<Customer>().AddAsync(cust);
        added.AddDomainEvent(new CreatedCustomerEvent(added));
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<CustomerDto>.SuccessAsync((CustomerDto)added, $"تم اضاقة العميل {added.Name}...")
            : await Result<CustomerDto>.FailureAsync("فشل في اضافة العميل");
    }
}
