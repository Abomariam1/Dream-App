using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Customers.Commands.Delete;

public record DeleteCustomerCommand(int Id) : IRequest<Result<int>>;

internal class DeleteCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCustomerCommand, Result<int>>
{
    public async Task<Result<int>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        if(request.Id == 0)
        {
            return await Result<int>.FailureAsync("يجب ادخال رقم العميل ....");
        }

        Customer customer = await unitOfWork.Repository<Customer>().GetByIdAsync(request.Id);
        if(customer == null)
        {
            return await Result<int>.FailureAsync("لم يتم ايجاد العميل");
        }

        await unitOfWork.Repository<Customer>().SoftDeleteAsync(customer.Id);
        int count = await unitOfWork.Save(cancellationToken);
        if(count > 0)
        {
            customer.AddDomainEvent(new DeleteCustomerEvent(customer));
            return await Result<int>.SuccessAsync(customer.Id, "Customer deleted...");
        }
        return await Result<int>.FailureAsync("لم يتم ايجاد العميل");

    }
}