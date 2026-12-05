using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Customers.Commands.Delete;

public record DeleteCustomerCommand(Guid Id) : IRequest<Result<Guid>>;

internal class DeleteCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCustomerCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        if(request.Id == Guid.Empty)
        {
            return await Result<Guid>.FailureAsync("يجب ادخال رقم العميل ....");
        }

        Customer customer = await unitOfWork.Repository<Customer>().GetByIdAsync(request.Id);
        if(customer == null)
        {
            return await Result<Guid>.FailureAsync("لم يتم ايجاد العميل");
        }

        await unitOfWork.Repository<Customer>().SoftDeleteAsync(customer.Id);
        int count = await unitOfWork.Save(cancellationToken);
        if(count > 0)
        {
            customer.AddDomainEvent(new DeleteCustomerEvent(customer));
            return await Result<Guid>.SuccessAsync(customer.Id, "Customer deleted...");
        }
        return await Result<Guid>.FailureAsync("لم يتم ايجاد العميل");

    }
}