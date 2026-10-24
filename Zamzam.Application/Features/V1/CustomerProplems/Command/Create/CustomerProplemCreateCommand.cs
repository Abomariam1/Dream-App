using MediatR;
using Zamzam.Application.DTOs.V1.Proplems;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerProplems.Command.Create;

public record CustomerProplemCreateCommand : IRequest<Result<CustomerProplemDto>>
{
    public int CustomerId { get; set; }
    public string Description { get; set; } = string.Empty;
    public ProplemType ProplemType { get; set; }
    public string? CreatedBy { get; set; }
}

internal class CustomerProplemCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustomerProplemCreateCommand, Result<CustomerProplemDto>>
{
    public async Task<Result<CustomerProplemDto>> Handle(CustomerProplemCreateCommand request, CancellationToken cancellationToken)
    {
        if(request.CustomerId == 0)
            return await Result<CustomerProplemDto>.FailureAsync("يجب ادخال العميل لتسجيل مشكلة");
        if(string.IsNullOrEmpty(request.Description))
            return await Result<CustomerProplemDto>.FailureAsync("يجب ادخال وصف المشكلة");

        var customer = await unitOfWork.Repository<Customer>().GetByIdAsync(request.CustomerId);
        var proplem = new CustomerProplem()
        {
            EntityId = Guid.CreateVersion7(),
            CustomerId = request.CustomerId,
            CustomerGuid = customer.EntityId,
            Description = request.Description,
            ProplemType = request.ProplemType,
            CreatedBy = request.CreatedBy
        };

        var toAdd = await unitOfWork.Repository<CustomerProplem>().AddAsync(proplem);
        toAdd.AddDomainEvent(new CustomerProplemCreatedEvent(toAdd));
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<CustomerProplemDto>.SuccessAsync((CustomerProplemDto)toAdd) :
             await Result<CustomerProplemDto>.FailureAsync("فشل في تسجب المشكلة");
    }
}
