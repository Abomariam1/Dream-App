using Dream.Application.DTOs.V1.Proplems;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.CustomerProplems.Command.Create;

public record CustomerProplemCreateCommand : IRequest<Result<CustomerProplemDto>>
{
    public Guid CustomerId { get; set; }
    public string Description { get; set; } = string.Empty;
    public ProplemType ProplemType { get; set; }
    public Guid? CreatedBy { get; set; }
}

internal class CustomerProplemCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CustomerProplemCreateCommand, Result<CustomerProplemDto>>
{
    public async Task<Result<CustomerProplemDto>> Handle(CustomerProplemCreateCommand request, CancellationToken cancellationToken)
    {
        if(request.CustomerId == Guid.Empty)
            return await Result<CustomerProplemDto>.FailureAsync("يجب ادخال العميل لتسجيل مشكلة");
        if(string.IsNullOrEmpty(request.Description))
            return await Result<CustomerProplemDto>.FailureAsync("يجب ادخال وصف المشكلة");

        var customer = await unitOfWork.Repository<Customer>().GetByIdAsync(request.CustomerId);
        var proplem = new CustomerProplem()
        {
            Id = Guid.CreateVersion7(),
            CustomerId = request.CustomerId,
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
