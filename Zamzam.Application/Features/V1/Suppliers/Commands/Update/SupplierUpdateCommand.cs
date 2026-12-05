using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Suppliers.Commands.Update;

public record SupplierUpdateCommand : IRequest<Result<SupplierDto>>
{
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Guid UpdatedBy { get; set; } = Guid.Empty;
    public DateTime UpdatedOn { get; set; }
}
internal class SupplierUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SupplierUpdateCommand, Result<SupplierDto>>
{
    public async Task<Result<SupplierDto>> Handle(SupplierUpdateCommand request, CancellationToken cancellationToken)
    {
        Supplier? toUpdate = await unitOfWork.Repository<Supplier>().Entities
            .Where(x => x.Id == request.SupplierId).FirstOrDefaultAsync(cancellationToken: cancellationToken);
        if(toUpdate == null)
        {
            return await Result<SupplierDto>.FailureAsync($"فشل في تعديل المورد {request.SupplierName}.");
        }
        toUpdate.Id = request.SupplierId;
        toUpdate.Name = request.SupplierName;
        toUpdate.Phone = request.Phone;
        toUpdate.Address = request.Address;
        toUpdate.UpdatedBy = request.UpdatedBy;
        toUpdate.UpdatedDate = request.UpdatedOn;
        Supplier? updated = await unitOfWork.Repository<Supplier>().UpdateAsync(toUpdate);
        SupplierDto dto = (SupplierDto)updated;
        int count = await unitOfWork.Save(cancellationToken);
        updated.AddDomainEvent(new SupplierUpdateEvent(updated));
        return count > 0 ? await Result<SupplierDto>.SuccessAsync(dto, $"تم تعديل العميل {dto.SupplierName} بنجاح")
            : await Result<SupplierDto>.FailureAsync($"فشل في تعديل العميل {dto.SupplierName}");
    }
}
